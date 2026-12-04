using MVCPlayWithMe.Controllers.ProductSupporting;
using MVCPlayWithMe.General;
using MVCPlayWithMe.Models;
using MVCPlayWithMe.Models.Order;
using MVCPlayWithMe.Models.ProductModel;
using MVCPlayWithMe.OpenPlatform.API.LazadaAPI;
using MVCPlayWithMe.OpenPlatform.API.ShopeeAPI.ShopeeOrder;
using MVCPlayWithMe.OpenPlatform.API.ShopeeAPI.ShopeeProduct;
using MVCPlayWithMe.OpenPlatform.API.TikiAPI;
using MVCPlayWithMe.OpenPlatform.API.TikiAPI.Event;
using MVCPlayWithMe.OpenPlatform.API.TikiAPI.Order;
using MVCPlayWithMe.OpenPlatform.API.TikiAPI.Product;
using MVCPlayWithMe.OpenPlatform.API.TikTokShopAPI;
using MVCPlayWithMe.OpenPlatform.Model;
using MVCPlayWithMe.OpenPlatform.Model.LazadaApp.LazadaOrder;
using MVCPlayWithMe.OpenPlatform.Model.LazadaApp.LazadaProduct;
using MVCPlayWithMe.OpenPlatform.Model.ShopeeApp.ShopeeOrder;
using MVCPlayWithMe.OpenPlatform.Model.ShopeeApp.ShopeeProduct;
using MVCPlayWithMe.OpenPlatform.Model.TikiApp.Order;
using MVCPlayWithMe.OpenPlatform.Model.TikiApp.Product;
using MVCPlayWithMe.OpenPlatform.Model.TikTokApp;
using MVCPlayWithMe.OpenPlatform.Model.TikTokApp.TikTokOrder;
using MVCPlayWithMe.OpenPlatform.Model.TikTokApp.TikTokProduct;
using MySqlConnector;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Threading.Tasks;
using System.Transactions;
using System.Web.Mvc;
using static MVCPlayWithMe.General.Common;
using static MVCPlayWithMe.OpenPlatform.CommonOpenPlatform;
using static MVCPlayWithMe.OpenPlatform.Model.TikiApp.Order.TikiOrderItemFilterByDate;
using ItemForCreate = MVCPlayWithMe.OpenPlatform.Model.ItemForCreate;

namespace MVCPlayWithMe.Controllers.OpenPlatform
{
    public class ProductECommerceController : BasicController
    {

        #region Xử lý item
        // GET: ProductECommerce
        public async Task<ActionResult> Index()
        {
            if ((await AuthentAdministratorAsync()) == null)
                return View("~/Views/Administrator/Login.cshtml");

            return View();
        }

        [HttpGet]
        public async Task<ActionResult> Item(string eType, string id)
        {
            if ((await AuthentAdministratorAsync()) == null)
                return View("~/Views/Administrator/Login.cshtml");

            //ViewDataGetListProductName();
            //ViewDataGetListCombo();

            return View();
        }

        [HttpPost]
        public async Task<string> GetProductAll(string eType)
        {
            List<CommonItem> lsCommonItem = null;
            if ((await AuthentAdministratorAsync()) == null)
            {
                return JsonConvert.SerializeObject(lsCommonItem);
            }

            if (eType == Common.eShopee)
            {
                lsCommonItem = await ShopeeGetProductAllAsync();
            }
            else if(eType == Common.eTiki)
            {
                lsCommonItem = await TikiGetProductAll();
            }
            else if(eType == Common.eLazada)
            {
                lsCommonItem = await LazadaGetProductAll();
            }
            else if(eType == Common.eTikTok)
            {
                lsCommonItem = await TikTokGetProductAll();
            }
            return JsonConvert.SerializeObject(lsCommonItem);
        }

        // Lấy sản phẩm NORMAL, tạo mới/cập nhật trong 1 tháng gần đây và chưa được lưu db
        [HttpPost]
        public async Task<string> GetNewItemOneMonth(string eType)
        {
            List<CommonItem> lsCommonItem = null;
            if ((await AuthentAdministratorAsync()) == null)
            {
                return JsonConvert.SerializeObject(lsCommonItem);
            }

            if (eType == Common.eShopee)
            {
                lsCommonItem = await ShopeeGetNewItemOneMonthAsync();
            }
            else if (eType == Common.eTiki)
            {
                lsCommonItem = await TikiGetNewItemOneMonth();
            }
            else if(eType == Common.eLazada)
            {
                lsCommonItem = await LazadaGetNewItemOneMonth();
            }
            else if(eType == Common.eTikTok)
            {
                lsCommonItem = await TikTokGetNewItemOneMonth();
            }

            return JsonConvert.SerializeObject(lsCommonItem);
        }

        [HttpPost]
        public async Task<string> GetItemFromId(string eType, string id)
        {
            CommonItem commonItem = null;
            if ((await AuthentAdministratorAsync()) == null)
            {
                return JsonConvert.SerializeObject(commonItem);
            }

            using (MySqlConnection conn = new MySqlConnection(MyMySql.connStr))
            {
                await conn.OpenAsync();
                if (eType == Common.eShopee)
                {
                    long lid = Common.ConvertStringToInt64(id);
                    if (lid != Int64.MinValue)
                    {
                        commonItem = await ShopeeGetItemFromIdConnectOutAsync(lid, conn);
                    }
                }
                else if (eType == Common.eTiki)
                {
                    int iid = Common.ConvertStringToInt32(id);
                    if (iid != Int32.MinValue)
                    {
                        commonItem = await TikiGetProductFromIdConnectOut(iid, conn);
                    }
                    else
                    {
                        MyLogger.GetInstance().Info("GetItemFromId call eType: " + eType + ", id: " + id);
                    }
                }
                else if (eType == Common.eLazada)
                {
                    long lid = Common.ConvertStringToInt64(id);
                    if (lid != Int64.MinValue)
                    {
                        commonItem = await LazadaGetItemFromIdConnectOut(lid, conn);
                    }
                }
                else if (eType == Common.eTikTok)
                {
                    long lid = Common.ConvertStringToInt64(id);
                    if (lid != Int64.MinValue)
                    {
                        commonItem = await TikTokGetItemFromIdConnectOut(lid, conn);
                    }
                }
            }
            return JsonConvert.SerializeObject(commonItem);
        }

        async Task<List<CommonItem>> ShopeeGetProductAllAsync()
        {
            List<CommonItem> lsCommonItem = new List<CommonItem>();
            List<ShopeeGetItemBaseInfoItem> lsShopeeBaseInfoItem = new List<ShopeeGetItemBaseInfoItem>();

            // Lấy toàn bộ sản phẩm Shopee mất thời gian
            lsShopeeBaseInfoItem = await ShopeeGetItemBaseInfo.ShopeeProductGetItemBaseInfoAllAsync();

            // Test chỉ lấy 1 page ~ 50 sản phẩm
            //lsShopeeItem = ShopeeGetItemBaseInfo.ShopeeProductGetItemBaseInfo_PageFisrstAsync();
            using (MySqlConnection conn = new MySqlConnection(MyMySql.connStr))
            {
                await conn.OpenAsync();

                try
                {
                    // Không tồn tại trong DB ta insert
                    foreach (var pro in lsShopeeBaseInfoItem)
                    {
                        CommonItem item = await CommonItem.CommonItemFromShopeeGetItemBaseInfoItemAsync(pro);
                        lsCommonItem.Add(item);
                        await ShopeeMySql.ShopeeInsertIfDontExistConnectOutAsync(item, conn);
                    }

                    await ShopeeMySql.ShopeeGetListCommonItemFromListShopeeItemConnectOutAsync(lsCommonItem, conn);

                    //// Cập nhật trạng thái item vào DB
                    //await ShopeeMySql.ShopeeUpdateStatusOfItemListToDbConnectOut(lsCommonItem, conn);
                }
                catch (Exception ex)
                {
                    MyLogger.GetInstance().Warn(ex.ToString());
                }
            }
            return lsCommonItem;
        }

        async Task<List<CommonItem>> LazadaGetProductAll()
        {
            List<CommonItem> lsCommonItem = new List<CommonItem>();

            try
            {
                // Lấy toàn bộ sản phẩm Lazada mất thời gian
                List<LazadaProduct>  lsLazadaProduct = await LazadaProductAPI.GetProductAll();

                using (MySqlConnection conn = new MySqlConnection(MyMySql.connStr))
                {
                    await conn.OpenAsync();
                    // Không tồn tại trong DB ta insert
                    foreach (var pro in lsLazadaProduct)
                    {
                        CommonItem item = new CommonItem(pro);
                        lsCommonItem.Add(item);
                        await LazadaMySql.LazadaInsertIfDontExistConnectOutAsync(item, conn);
                    }

                    await LazadaMySql.LazadaGetListCommonItemFromListItemConnectOutAsync(lsCommonItem, conn);
                }
            }
            catch (Exception ex)
            {
                MyLogger.GetInstance().Warn(ex.ToString());
            }
            return lsCommonItem;
        }

        async Task<List<CommonItem>> TikTokGetCommonItemsFromTikTokProductDetails(List<TikTokProductDetail> productDetails)
        {
            List<CommonItem> lsCommonItem = new List<CommonItem>();

            try
            {
                using (MySqlConnection conn = new MySqlConnection(MyMySql.connStr))
                {
                    await conn.OpenAsync();
                    // Không tồn tại trong DB ta insert
                    foreach (var pro in productDetails)
                    {
                        CommonItem item = new CommonItem(pro);
                        lsCommonItem.Add(item);
                        await TikTokMySql.TikTokInsertIfDontExistConnectOutAsync(item, conn);
                    }

                    await TikTokMySql.TikTokGetListCommonItemFromListItemConnectOutAsync(lsCommonItem, conn);
                }
            }
            catch (Exception ex)
            {
                MyLogger.GetInstance().Warn(ex.ToString());
            }
            return lsCommonItem;
        }

        async Task<List<CommonItem>> TikTokGetProductAll()
        {
            List<CommonItem> lsCommonItem = new List<CommonItem>();

            // Lấy toàn bộ sản phẩm TikTok mất thời gian
            List<TikTokProductDetail> products = await TikTokShopProductAPI.GetProductDetailsAllAsync();
            lsCommonItem =  await TikTokGetCommonItemsFromTikTokProductDetails(products);

            return lsCommonItem;
        }

        async Task<List<CommonItem>> TikTokGetNewItemOneMonth()
        {
            List<CommonItem> lsCommonItem = new List<CommonItem>();

            // Lấy danh sách sản phẩm TikTok trong 1 tháng gần đây
            List<TikTokProductDetail> products =
                await TikTokShopProductAPI.GetProductDetailsByCreateTimeAsync(TikTokProductTimeRange.ThirtyDays);

            //var tiktokProduct = await TikTokShopProductAPI.GetProductDetailAsync("1738501953134363680");
            //List<TikTokProductDetail> products = new List<TikTokProductDetail> { tiktokProduct };

            lsCommonItem = await TikTokGetCommonItemsFromTikTokProductDetails(products);

            return lsCommonItem;
        }

        private async Task<CommonItem> TikTokGetItemFromIdConnectOut(long id, MySqlConnection conn)
        {
            TikTokProductDetail pro = await TikTokShopProductAPI.GetProductDetailAsync(id.ToString());
            if (pro == null)
            {
                return null;
            }

            CommonItem item = new CommonItem(pro);
            try
            {
                // Không tồn tại trong DB ta insert
                await TikTokMySql.TikTokInsertIfDontExistConnectOutAsync(item, conn);

                await TikTokMySql.TikTokGetItemFromIdConnectOutAsync(id, item, conn);
            }
            catch (Exception ex)
            {
                MyLogger.GetInstance().Warn(ex.ToString());
            }
            return item;
        }

        async Task<List<CommonItem>> ShopeeGetNewItemOneMonthAsync()
        {
            List<CommonItem> lsCommonItem = new List<CommonItem>();

            // Lấy danh sách item trong khoảng 1 tháng, trạng thái NORMAL
            long update_time_to = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
            List<ShopeeItem> ls = await ShopeeGetItemList.ShopeeProductGetNormal_ItemListAsync(
                update_time_to - 31 * 24 * 3600,
                update_time_to);

            try
            {
                using (MySqlConnection conn = new MySqlConnection(MyMySql.connStr))
                {
                    await conn.OpenAsync();
                    List<ShopeeGetItemBaseInfoItem> lsShopeeBaseInfoItem =
                        await ShopeeGetItemBaseInfo.ShopeeProductGetListItemBaseInforFromListShopeeItemAsync(ls);
                    foreach (var pro in lsShopeeBaseInfoItem)
                    {
                        CommonItem item = await CommonItem.CommonItemFromShopeeGetItemBaseInfoItemAsync(pro);
                        // Không tồn tại trong DB ta insert
                        if (!await ShopeeMySql.ShopeeInsertIfDontExistConnectOutAsync(item, conn))
                        {
                            lsCommonItem.Add(item);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MyLogger.GetInstance().Warn(ex.ToString());
            }
            return lsCommonItem;
        }

        async Task<List<CommonItem>> LazadaGetNewItemOneMonth()
        {
            List<CommonItem> lsCommonItem = new List<CommonItem>();

            try
            {
                List<LazadaProduct> lsLazadaProduct = await LazadaProductAPI.GetNewProductOneMonth();
                using (MySqlConnection conn = new MySqlConnection(MyMySql.connStr))
                {
                    await conn.OpenAsync();
                    foreach (var pro in lsLazadaProduct)
                    {
                        CommonItem item = new CommonItem(pro);
                        // Không tồn tại trong DB ta insert
                        if ( !await LazadaMySql.LazadaInsertIfDontExistConnectOutAsync(item, conn))
                        {
                            lsCommonItem.Add(item);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MyLogger.GetInstance().Warn(ex.ToString());
            }
            return lsCommonItem;
        }

        public async Task<List<CommonItem>> TikiGetProductAll()
        {
            List<CommonItem> lsCommonItem = new List<CommonItem>();
            List<TikiProduct> lsTikiItem = new List<TikiProduct>();
            lsTikiItem = await GetListProductTiki.GetListLatestProductsFromOneShop();

            using (MySqlConnection conn = new MySqlConnection(MyMySql.connStr))
            {
                await conn.OpenAsync();

                await TikiMySql.TikiGetListCommonItemFromListTikiProductConnectOutAsync(lsTikiItem, lsCommonItem, conn);

                // Không tồn tại trong DB ta insert
                foreach (var item in lsCommonItem)
                {
                    await TikiMySql.TikiInsertIfDontExistConnectOutAsync(item, conn);
                }
                //// Cập nhật trạng thái item vào DB
                //await TikiMySql.TikiUpdateStatusOfItemListToDbConnectOut(lsCommonItem, conn);
            }
            return lsCommonItem;
        }

        private async Task<List<CommonItem>> TikiGetNewItemOneMonth()
        {
            List<CommonItem> lsCommonItem = new List<CommonItem>();
            DateTime dtNow = DateTime.Now;
            List<TikiProduct> lsTikiItem = await GetListProductTiki.TikiProductGetNormal_ItemList(dtNow.AddDays(-31), dtNow);

            using (MySqlConnection conn = new MySqlConnection(MyMySql.connStr))
            {
                await conn.OpenAsync();
                try
                {
                    foreach (var pro in lsTikiItem)
                    {
                        CommonItem item = new CommonItem(pro);
                        // Không tồn tại ta thêm vào danh sách
                        if (!await TikiMySql.TikiInsertIfDontExistConnectOutAsync(item, conn))
                        {
                            lsCommonItem.Add(item);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MyLogger.GetInstance().Warn(ex.ToString());
                }
            }
            return lsCommonItem;
        }

        private async Task<CommonItem> ShopeeGetItemFromIdConnectOutAsync(long id, MySqlConnection conn)
        {
            ShopeeGetItemBaseInfoItem pro = await ShopeeGetItemBaseInfo.ShopeeProductGetItemBaseInfoFromIdAsync(id);
            if (pro == null)
            {
                return null;
            }

            CommonItem item = await CommonItem.CommonItemFromShopeeGetItemBaseInfoItemAsync(pro);
            try
            {
                // Không tồn tại trong DB ta insert
                await ShopeeMySql.ShopeeInsertIfDontExistConnectOutAsync(item, conn);

                await ShopeeMySql.ShopeeGetItemFromIdConnectOutAsync(id, item, conn);
            }
            catch (Exception ex)
            {
                MyLogger.GetInstance().Warn(ex.ToString());
            }
            return item;
        }

        private async Task<CommonItem> LazadaGetItemFromIdConnectOut(long id, MySqlConnection conn)
        {
            LazadaProduct pro = await LazadaProductAPI.GetProductItem(id);
            if (pro == null)
            {
                return null;
            }

            CommonItem item = new CommonItem(pro);
            try
            {
                // Không tồn tại trong DB ta insert
                await LazadaMySql.LazadaInsertIfDontExistConnectOutAsync(item, conn);

                await LazadaMySql.LazadaGetItemFromIdConnectOutAsync(id, item, conn);
            }
            catch (Exception ex)
            {
                MyLogger.GetInstance().Warn(ex.ToString());
            }
            return item;
        }

        private async Task<MySqlResultState> UpdateMapping(string eType, List<CommonForMapping> ls)
        {
            MySqlResultState result = null;
            if (eType == Common.eShopee)
            {
                result = await ShopeeMySql.ShopeeUpdateMappingAsync(ls);
            }
            else if(eType == Common.eTiki)
            {
                result = await TikiMySql.TikiUpdateMappingAsync(ls);
            }
            else if (eType == Common.eLazada)
            {
                result = await LazadaMySql.LazadaUpdateMappingAsync(ls);
            }
            else if (eType == Common.eTikTok)
            {
                result = await TikTokMySql.TikTokUpdateMappingAsync(ls);
            }

            return result;
        }

        private async Task<CommonItem> TikiGetProductFromIdConnectOut(int id, MySqlConnection conn)
        {
            TikiProduct pro = null;
            pro = await GetListProductTiki.GetProductFromOneShop(id);

            if (pro == null || pro.created_by != TikiConstValues.cstrCreatedBy)
            {
                return null;
            }

            CommonItem item = new CommonItem(pro);
            if(!string.IsNullOrEmpty(item.imageSrc)) // Không có ảnh đại diện, có thể đây là sản phẩm cha ảo
            {
                // Không tồn tại trong DB ta insert
                await TikiMySql.TikiInsertIfDontExistConnectOutAsync(item, conn);
                await TikiMySql.TikiGetItemFromIdConnectOutAsync(id, item, conn);
            }

            return item;
        }

        /// <summary>
        /// str có dạng: itemId,modelId,productId,productQuantity,...,itemId,modelId,productId,productQuantity
        /// model chưa được mapping có dạng: "itemId,modelId,,,"
        /// với tiki: chỉ có itemId
        /// NOTE: Tất cả thuộc 1 item, tức chỉ có 1 itemId dù xuất hiện nhiều lần
        /// </summary>
        /// <param name="str"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<string> UpdateMapping(string eType, string str)
        {
            MySqlResultState result;
            if ((await AuthentAdministratorAsync()) == null)
            {
                return JsonConvert.SerializeObject(new MySqlResultState(EMySqlResultState.AUTHEN_FAIL, MySqlResultState.authenFailMessage));
            }
            List<CommonForMapping> ls = new List<CommonForMapping>();
            string[] values = str.Split(',');
            int length = values.Length;
            for(int i = 0; i < length; i = i + 4)
            {
                // Nếu model chưa được mapping productId, productQuantity là: System.Int32.MinValue;
                if (ls.Count > 0 && ls[ls.Count - 1].modelId == Common.ConvertStringToInt64(values[i + 1]))
                {
                    if (!string.IsNullOrEmpty(values[i + 2]) && !string.IsNullOrEmpty(values[i + 3]))
                    {
                        ls[ls.Count - 1].lsProductId.Add(Common.ConvertStringToInt32(values[i + 2]));
                        ls[ls.Count - 1].lsProductQuantity.Add(Common.ConvertStringToInt32(values[i + 3]));
                    }
                }
                else
                {
                    CommonForMapping commonForMapping = new CommonForMapping();
                    commonForMapping.itemId = Common.ConvertStringToInt64(values[i]);
                    commonForMapping.modelId = Common.ConvertStringToInt64(values[i + 1]);
                    if (!string.IsNullOrEmpty(values[i + 2]) && !string.IsNullOrEmpty(values[i + 3]))
                    {
                        commonForMapping.lsProductId.Add(Common.ConvertStringToInt32(values[i + 2]));
                        commonForMapping.lsProductQuantity.Add(Common.ConvertStringToInt32(values[i + 3]));
                    }

                    ls.Add(commonForMapping);
                }
            }
            result = await UpdateMapping(eType, ls);
            return JsonConvert.SerializeObject(result);
        }

        [HttpGet]
        public async Task<ActionResult> ItemOnDB()
        {
            if ((await AuthentAdministratorAsync()) == null)
                return View("~/Views/Administrator/Login.cshtml");

            return View();
        }

        [HttpPost]
        public async Task<string> GetItemOnDB(string eType)
        {
            List<CommonItem> ls = new List<CommonItem>();
            if ((await AuthentAdministratorAsync()) == null)
            {
                return JsonConvert.SerializeObject(ls);
            }

            using (MySqlConnection conn = new MySqlConnection(MyMySql.connStr))
            {
                await conn.OpenAsync();
                if (eType == Common.eShopee)
                {
                    ls = await ShopeeMySql.ShopeeGetItemOnDBAsync(conn);
                }
                else if (eType == Common.eTiki)
                {
                    ls = await TikiMySql.TikiGetItemOnDBAsync(conn);
                }
                else if (eType == Common.eLazada)
                {
                    ls = await LazadaMySql.LazadaGetItemOnDBAsync(conn);
                }
                else if (eType == Common.eTikTok)
                {
                    ls = await TikTokMySql.TikTokGetItemOnDBAsync(conn);
                }
            }
            return JsonConvert.SerializeObject(ls);
        }

        // Nếu tên sản phẩm trên sàn bao gồm cả tên combo, tên sản phẩm trong kho thì mapping tương ứng
        [HttpPost]
        public async Task<string> AutoUpdateMapping(string eType)
        {
            if ((await AuthentAdministratorAsync()) == null)
            {
                return JsonConvert.SerializeObject(new MySqlResultState(EMySqlResultState.AUTHEN_FAIL, MySqlResultState.authenFailMessage));
            }

            MySqlResultState resultState = new MySqlResultState();
            using (MySqlConnection conn = new MySqlConnection(MyMySql.connStr))
            {
                try
                {
                    await conn.OpenAsync();
                    //// Lấy danh sách combo, sản phẩm thuộc combo trong kho
                    //ComboMySql comboMysql = new ComboMySql();
                    //List<Combo> lsCombo = comboMysql.GetListComboIncludeSimpleProducts(conn);
                    // Lấy danh sách sản phẩm trong kho đơn giản
                    List<Product> lsProduct =await ProductMySql.GetSimpleComboCategoryAllConnectOutAsync(conn);
                    string nameTemp = "";
                    if (eType == Common.eTiki)
                    {
                        // Lấy danh sách sản phẩm trên sàn chưa mapping
                        Dictionary<int, string> dic = await TikiMySql.TikiGetListItemDontMappingAsync(conn);
                        foreach(var item in dic)
                        {
                            foreach (var pro in lsProduct)
                            {
                                nameTemp = Product.GenerateName(pro);
                                if(nameTemp == item.Value)
                                {
                                    await TikiMySql.TikiUpdateMappingSignleAsync(item.Key, pro.id, 1, conn);
                                    break;
                                }
                            }
                        }
                    }
                    else
                    {
                        resultState.State = EMySqlResultState.DONT_EXIST;
                        resultState.Message = "Chưa hỗ trợ sàn " + eType;
                    }
                }
                catch(Exception ex)
                {
                    Common.SetResultException(ex, resultState);
                }
            }
            return JsonConvert.SerializeObject(resultState);
        }

        // Xóa item trên db
        [HttpPost]
        public async Task<string> DeleteItemOnDB(string eType, string itemId)
        {
            if ((await AuthentAdministratorAsync()) == null)
            {
                return JsonConvert.SerializeObject(new MySqlResultState(EMySqlResultState.AUTHEN_FAIL, MySqlResultState.authenFailMessage));
            }

            MySqlResultState resultState = null;
            if (eType == Common.eShopee)
            {
                long id = Common.ConvertStringToInt64(itemId);
                resultState = await ShopeeMySql.ShopeeDeleteItemOnDBAsync(id);
            }
            else if (eType == Common.eTiki)
            {
                int id = Common.ConvertStringToInt32(itemId);
                resultState = await TikiMySql.TikiDeleteItemOnDBAsync(id);
            }
            return JsonConvert.SerializeObject(resultState);
        }

        // Xóa model Shopee trên db => Disable
        [HttpPost]
        public async Task<string> DeleteShopeeModelOnDB(string eType, string modelId)
        {
            if ((await AuthentAdministratorAsync()) == null)
            {
                return JsonConvert.SerializeObject(new MySqlResultState(EMySqlResultState.AUTHEN_FAIL, MySqlResultState.authenFailMessage));
            }

            MySqlResultState resultState = null;
            if (eType == Common.eShopee)
            {
                long id = Common.ConvertStringToInt64(modelId);
                resultState = await ShopeeMySql.ShopeeDisableModelOnDBAsync(id);
            }
            return JsonConvert.SerializeObject(resultState);
        }

        [HttpPost]
        public async Task<string> CopyImageFromTMDTToWarehouseProduct(string eType,
            string imageUrl, string productId)
        {
            if ((await AuthentAdministratorAsync()) == null)
            {
                return JsonConvert.SerializeObject(new MySqlResultState(EMySqlResultState.AUTHEN_FAIL, MySqlResultState.authenFailMessage));
            }

            MySqlResultState resultState = new MySqlResultState();

            string path = Common.GetAbsoluteProductMediaFolderPath(productId);
            if (path == null)
            {
                path = Common.CreateAbsoluteProductMediaFolderPath(productId);
            }
            else// Nếu đã tồn tại ảnh trong thư mục thì return
            {
                string[] files = Directory.GetFiles(path);

                foreach (var f in files)
                {
                    if (ImageExtensions.Contains(Path.GetExtension(f).ToLower()))
                    {
                        resultState.State = EMySqlResultState.EXIST;
                        resultState.Message = "Sản phẩm đã có ảnh";
                        return JsonConvert.SerializeObject(resultState);
                    }
                }
            }

            //ShopeeGetItemBaseInfoItem pro =
            //            ShopeeGetItemBaseInfo.ShopeeProductGetItemBaseInfoFromId(
            //                Common.ConvertStringToInt64(itemId));
            //if (pro != null)
            //{
            //    string url = "";

            //    // Lấy imageSrc cho model nếu có
            //    if (pro.has_model)
            //    {
            //        ShopeeGetModelListResponse obj =
            //            ShopeeGetModelList.ShopeeProductGetModelList(pro.item_id);
            //        if (obj != null)
            //        {
            //            ShopeeGetModelList_TierVariation tierVar = obj.tier_variation[0];
            //            int count = tierVar.option_list.Count;
            //            for (int i = 0; i < count; i++)
            //            {
            //                ShopeeGetModelList_Model model = CommonItem.GetModelFromModelListResponse(obj, i);
            //                ShopeeGetModelList_TierVariation_Option option = tierVar.option_list[i];
            //                // Lấy ảnh đại diện
            //                if (option.image != null)
            //                {
            //                    if (Common.ConvertStringToInt64(modelId) == model.model_id)
            //                    {
            //                        url = option.image.image_url;
            //                        break;
            //                    }
            //                }
            //            }
            //        }
            //    }
            //    else
            //    {
            //        url = pro.image.image_url_list[0];
            //    }

            //    // Tải ảnh
            //    Common.DownloadImageAddWaterMarkAndReduce(url, Path.Combine(path, "0.jfif"));
            //}
            //else
            //{
            //    resultState.State = EMySqlResultState.INVALID;
            //    resultState.Message = "Không lấy được thông tin. Vui lòng thử lại sau";
            //}

            if (eType == eShopee)
            {
                Common.DownloadImageAddWaterMarkAndReduce(imageUrl, Path.Combine(path, "0.jfif"), false);
            }
            else if (eType == eTiki)
            {
                // Lấy phần mở rộng
                string fileExtension = Path.GetExtension(imageUrl);
                if (!string.IsNullOrEmpty(fileExtension))
                {
                    Common.DownloadImageAddWaterMarkAndReduce(imageUrl, Path.Combine(path, "0" + fileExtension), false);
                }
            }

            return JsonConvert.SerializeObject(resultState);
        }
        #endregion

        #region Xử lý đơn hàng
        [HttpGet]
        public async Task<ActionResult> Order()
        {
            if ((await AuthentAdministratorAsync()) == null)
                return View("~/Views/Administrator/Login.cshtml");

            return View();
        }

        // Phục vụ test tạm thời
        private async Task<string> GetListOrderTemporary(int fromTo, int orderStatus)
        {
            DateTime time_from, time_to;
            time_from = DateTime.Today;
            time_to = DateTime.Today;
            if ((EnumOrderItemFilterByDate)fromTo == EnumOrderItemFilterByDate.today)
                time_from = time_to.AddDays(-1);
            else if ((EnumOrderItemFilterByDate)fromTo == EnumOrderItemFilterByDate.last7days)
                time_from = time_to.AddDays(-7);
            else if ((EnumOrderItemFilterByDate)fromTo == EnumOrderItemFilterByDate.last30days)
                time_from = time_to.AddDays(-30);

            CommonOrderStatus commonOrderStatus = (CommonOrderStatus)orderStatus;

            return JsonHelper.SerializeObject(await OrderMySql.GetListCommonOrderByDateTime_StatusAsync(time_from, commonOrderStatus));
        }

        /// <summary>
        /// Cần lấy danh sách order và booking
        /// </summary>
        /// <param name="fromTo"> 0: 1 ngày, 1: 7 ngày, 2: 30 ngày</param>
        /// <param name="orderStatus"> 0: tất cả, 1: Cần gửi hàng, 2: Hủy</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<string> GetListOrder(int fromTo, int orderStatus)
        {
            //// Temporary
            //return await GetListOrderTemporary(fromTo, orderStatus);

            List<CommonOrder> lsCommonOrder = new List<CommonOrder>();
            if ((await AuthentAdministratorAsync()) == null)
            {
                return JsonHelper.SerializeObject(lsCommonOrder);
            }
            CommonOrderStatus commonOrderStatus = (CommonOrderStatus)orderStatus;
            // Lấy đơn hàng tiki
            List<TikiOrder> lsOrderTikiFullInfo;
            lsOrderTikiFullInfo = await TikiGetListOrders.GetListOrderAShop((EnumOrderItemFilterByDate)fromTo, commonOrderStatus);
            if(lsOrderTikiFullInfo != null)
            {
                foreach(var order in lsOrderTikiFullInfo)
                {
                    lsCommonOrder.Add(new CommonOrder(order));
                }
            }

            // Lấy đơn hàng của Shopee, Lazada
            List<ShopeeOrderDetail> lsOrderShopeeFullInfo = null ;
            List<ShopeeBookingDetail> lsBookingShopeeFullInfo = null;

            List<LazadaOrder> lsOrderLazadaFullInfo = null;
            List<TikTokOrder> lsOrderTikTokFullInfo = null;
            DateTime time_from, time_to;
            time_from = DateTime.Today;
            time_to = DateTime.Today;

            TikTokOrderTimeRange tikTokOrderTimeRange = TikTokOrderTimeRange.OneDay;
            if ((EnumOrderItemFilterByDate)fromTo == EnumOrderItemFilterByDate.today)
            {
                time_from = time_to.AddDays(-1);
            }
            else if ((EnumOrderItemFilterByDate)fromTo == EnumOrderItemFilterByDate.last7days)
            {
                time_from = time_to.AddDays(-7);
                tikTokOrderTimeRange = TikTokOrderTimeRange.SevenDays;
            }
            else if ((EnumOrderItemFilterByDate)fromTo == EnumOrderItemFilterByDate.last30days)
            {
                time_from = time_to.AddDays(-30);
                tikTokOrderTimeRange = TikTokOrderTimeRange.ThirtyDays;
            }
            time_to = DateTime.Now.AddDays(1).Date;

            using (MySqlConnection conn = new MySqlConnection(MyMySql.connStr))
            {
                await conn.OpenAsync();

                // Lấy đơn hàng của shopee, lazada, tiktok
                if (commonOrderStatus == CommonOrderStatus.CANCELLED)
                {
                    // Shopee
                    lsOrderShopeeFullInfo = await ShopeeGetOrderDetail.ShopeeOrderGetOrderDetailAllAsync(
                    time_from,
                    time_to,
                    ShopeeOrderStatus.shopeeOrderStatusArray[(int)ShopeeOrderStatus.EnumShopeeOrderStatus.CANCELLED],
                    conn);

                    lsBookingShopeeFullInfo = await ShopeeGetBookingDetail.ShopeeOrderGetBookingDetailAllAsync(
                        time_from,
                        time_to,
                        ShopeeOrderStatus.shopeeBookingStatusArray[(int)ShopeeOrderStatus.EnumShopeeBookingStatus.CANCELLED],
                        conn);

                    // Lazada
                    lsOrderLazadaFullInfo = await LazadaOrderAPI.LazadaGetOrdersDetailCanceledAsync(time_from);

                    // Tiktok
                    lsOrderTikTokFullInfo =
                        await TikTokShopOrderAPI.TikTokGetOrdersStatusCanceledAsync(tikTokOrderTimeRange);

                }
                else if (commonOrderStatus == CommonOrderStatus.READY_TO_SHIP_PROCESSED)
                {
                    // Shopee
                    lsOrderShopeeFullInfo = await ShopeeGetOrderDetail.ShopeeOrderGetOrderDetailToPickUpAsync(
                    time_from,
                    time_to,
                    conn);

                    lsBookingShopeeFullInfo = await ShopeeGetBookingDetail.ShopeeOrderGetBookingDetailToPickUpAsync(
                        time_from,
                        time_to,
                        conn);

                    // Lazada
                    lsOrderLazadaFullInfo = await LazadaOrderAPI.LazadaGetOrdersDetailReadyToShipAsync(time_from);

                    // Tiktok
                    lsOrderTikTokFullInfo =
                        await TikTokShopOrderAPI.TikTokGetOrdersStatusReadyToShipAsync(tikTokOrderTimeRange);
                }
                // Shopee không hỗ trợ lọc order status theo TO_CONFIRM_RECEIVE
                //else if(eOrderStatus == CommonOrderStatus.TO_CONFIRM_RECEIVE)
                //{
                //    // Shopee
                //    lsOrderShopeeFullInfo = await ShopeeGetOrderDetail.ShopeeOrderGetOrderDetailToConfirmReceiveAsync(
                //    time_from,
                //    time_to,
                //    conn);


                //    // Lazada
                //    lsOrderLazadaFullInfo = await LazadaOrderAPI.LazadaGetOrdersDetailToConfirmReceiveAsync(time_from);
                //}
                else
                {
                    // Shopee
                    lsOrderShopeeFullInfo = await ShopeeGetOrderDetail.ShopeeOrderGetOrderDetailAllAsync(
                        time_from,
                        time_to,
                        ShopeeOrderStatus.shopeeOrderStatusArray[(int)ShopeeOrderStatus.EnumShopeeOrderStatus.ALL],
                        conn);

                    lsBookingShopeeFullInfo = await ShopeeGetBookingDetail.ShopeeOrderGetBookingDetailAllAsync(
                        time_from,
                        time_to,
                        ShopeeOrderStatus.shopeeBookingStatusArray[(int)ShopeeOrderStatus.EnumShopeeBookingStatus.ALL],
                        conn);

                    // Lazada
                    lsOrderLazadaFullInfo = await LazadaOrderAPI.LazadaGetOrdersDetailAllAsync(time_from);

                    // Tiktok
                    lsOrderTikTokFullInfo =
                        await TikTokShopOrderAPI.TikTokGetOrdersStatusAllAsync(tikTokOrderTimeRange);
                }

                // Shopee
                if (lsOrderShopeeFullInfo != null)
                {
                    foreach (var order in lsOrderShopeeFullInfo)
                    {
                        lsCommonOrder.Add(new CommonOrder(order));
                    }
                }

                if (lsBookingShopeeFullInfo != null)
                {
                    foreach (var order in lsBookingShopeeFullInfo)
                    {
                        //if (string.IsNullOrEmpty(order.order_sn))
                        //{
                        //    // Đảm bảo chưa có đơn matched
                        lsCommonOrder.Add(new CommonOrder(order));
                        //}
                    }
                }

                // Lazada
                if (lsOrderLazadaFullInfo != null)
                {
                    foreach (var order in lsOrderLazadaFullInfo)
                    {
                        lsCommonOrder.Add(new CommonOrder(order));
                    }
                }
                // Tiktok
                if (lsOrderTikTokFullInfo != null)
                {
                    foreach (var order in lsOrderTikTokFullInfo)
                    {
                        lsCommonOrder.Add(new CommonOrder(order));
                    }
                }
            }

            // Lấy đơn hàng của web Play With Me, đơn thủ công
            lsCommonOrder.AddRange(await OrderMySql.GetListCommonOrderByDateTime_StatusAsync(time_from, commonOrderStatus));

            // Cập nhật trạng thái đơn hàng: giữ chỗ / hủy giữ chỗ / đã đóng / đã hoàn
            await OrderMySql.GetOrderStatusInWarehouseToCommonOrderAsync(lsCommonOrder);
            return JsonHelper.SerializeObject(lsCommonOrder);
        }

        // Từ tên sàn, mã đơn hoặc mã vận đơn (với sàn SHOPEE, LAZADA) hoặc mã booking lấy được thông tin CommonOrder
        [HttpPost]
        public async Task<string> GetOrderFromOrderSN_TrackingNumber(string ecommerce,
            string sn_trackingNumber,
            int isBookingCode) // 0: tức là false, ngược lại là true
        {
            List<CommonOrder> lsCommonOrder = new List<CommonOrder>();
            if ((await AuthentAdministratorAsync()) == null)
            {
                return JsonHelper.SerializeObject(lsCommonOrder);
            }
            CommonOrder commonOrder = null;

            if (ecommerce == Common.eShopee)
            {
                // Lấy mã đơn hàng từ DB dựa vào tham số mã đơn hàng hoặc mã vận đơn
                using (MySqlConnection conn = new MySqlConnection(MyMySql.connStr))
                {
                    await conn.OpenAsync();
                    if (isBookingCode == 0)
                    {
                        var (sn, trackingNumber) = await TikiMySql.GetSN_TrackingNumberFromSN_TrackingNumberConnectOutAsync(
                            sn_trackingNumber, EECommerceType.SHOPEE, conn);

                        if (string.IsNullOrEmpty(sn)) // Vì push message xịt, nên chưa có thông tin mã đơn
                        {
                            // Ta cần lấy sn từ mã đơn / vận đơn
                            sn = sn_trackingNumber; // Nếu người dùng nhập mã vận đơn ở đây thì không tìm thấy dữ liệu chi tiết đơn hàng từ sàn
                        }
                        ShopeeOrderDetail shopeeOrderDetail =
                        await ShopeeGetOrderDetail.ShopeeOrderGetOrderDetailFromOrderSNAsync(sn);

                        if (shopeeOrderDetail != null)
                        {
                            shopeeOrderDetail.shipCode = trackingNumber;
                            commonOrder = new CommonOrder(shopeeOrderDetail);
                        }
                    }
                    else
                    {
                        var (sn, trackingNumber) = await TikiMySql.GetBookingSN_TrackingNumberFromSN_TrackingNumberConnectOutAsync(
                            sn_trackingNumber, EECommerceType.SHOPEE, conn);

                        if (string.IsNullOrEmpty(sn)) // Vì push message xịt, nên chưa có thông tin mã booking
                        {
                            // Ta cần lấy sn từ mã đơn / vận đơn
                            sn = sn_trackingNumber; // Nếu người dùng nhập mã vận đơn ở đây thì không tìm thấy dữ liệu chi tiết đơn hàng từ sàn
                        }
                        // Lấy chi tiết booking
                        ShopeeBookingDetail detail =
                            await ShopeeGetBookingDetail.ShopeeOrderGetBookingDetailFromBookingSNAsync(sn);
                        if (detail != null)
                        {
                            commonOrder = new CommonOrder(detail); ;
                        }
                    }
                }
            }
            else if (ecommerce == Common.eLazada)
            {
                // Lấy mã đơn hàng từ DB dựa vào tham số mã đơn hàng hoặc mã vận đơn
                using (MySqlConnection conn = new MySqlConnection(MyMySql.connStr))
                {
                    await conn.OpenAsync();
                    var (sn, trackingNumber) = await TikiMySql.GetSN_TrackingNumberFromSN_TrackingNumberConnectOutAsync(
                        sn_trackingNumber, EECommerceType.LAZADA, conn);

                    if (string.IsNullOrEmpty(sn)) // Vì push message xịt, nên chưa có thông tin mã đơn
                    {
                        // Ta cần lấy sn từ mã đơn
                        sn = sn_trackingNumber; // Nếu người dùng nhập mã vận đơn ở đây thì không tìm thấy dữ liệu chi tiết đơn hàng từ sàn
                    }
                    long order_id = Common.ConvertStringToInt64(sn);
                    if (order_id > 0)
                    {
                        LazadaOrder orderDetail =
                        await LazadaOrderAPI.LazadaGetOrderDetailAsync(order_id);

                        if (orderDetail != null)
                        {
                            commonOrder = new CommonOrder(orderDetail);
                        }
                    }
                }
            }
            else if (ecommerce == Common.eTiki)
            {
                // Lấy mã đơn hàng từ DB dựa vào tham số mã đơn hàng hoặc mã vận đơn
                using (MySqlConnection conn = new MySqlConnection(MyMySql.connStr))
                {
                    await conn.OpenAsync();
                    var (sn, trackingNumber) = await TikiMySql.GetSN_TrackingNumberFromSN_TrackingNumberConnectOutAsync(
                        sn_trackingNumber, EECommerceType.LAZADA, conn);

                    if (string.IsNullOrEmpty(sn)) // Vì push message xịt, nên chưa có thông tin mã đơn
                    {
                        // Ta cần lấy sn từ mã đơn
                        sn = sn_trackingNumber; // Nếu người dùng nhập mã vận đơn ở đây thì không tìm thấy dữ liệu chi tiết đơn hàng từ sàn
                    }

                    TikiOrder tikiOrder = await TikiGetListOrders.TikiGetOrderFromCode(sn);
                    if (tikiOrder != null)
                    {
                        commonOrder = new CommonOrder(tikiOrder);
                    }
                }
            }
            else if (ecommerce == Common.eTikTok)
            {
                TikTokOrder tikTokOrder = await TikTokShopOrderAPI.TikTokGetOrderDetailAsync(sn_trackingNumber);
                if (tikTokOrder != null)
                {
                    commonOrder = new CommonOrder(tikTokOrder);
                }
            }

            if (commonOrder != null)
            {
                lsCommonOrder.Add(commonOrder);
            }

            // Cập nhật trạng thái đơn hàng: giữ chỗ / hủy giữ chỗ / đã đóng / đã hoàn
            await OrderMySql.GetOrderStatusInWarehouseToCommonOrderAsync(lsCommonOrder);

            return JsonHelper.SerializeObject(lsCommonOrder);
        }

        [HttpPost]
        public async Task<string> GetOrderDetail(string ecommerce,
            string orderCode)
        {

            if ((await AuthentAdministratorAsync()) == null)
            {
                return JsonHelper.SerializeObject(null);
            }

            CommonOrder commonOrder = null;
            using (MySqlConnection conn = new MySqlConnection(MyMySql.connStr))
            {
                await conn.OpenAsync();
                {
                    commonOrder = await CommonProductSupporting.GetOrderDetailIncludeDiscount(ecommerce, orderCode, conn);
                }
            }

            return JsonHelper.SerializeObject(commonOrder);
        }

        /// <summary>
        /// Load lại mapping, sản phẩm trong 1 order
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<string> ReloadOneOrder(string commonOrder)
        {
            CommonOrder order = JsonConvert.DeserializeObject<CommonOrder>(commonOrder);
            if ((await AuthentAdministratorAsync()) == null)
            {
                return JsonHelper.SerializeObject(order);
            }

            using (MySqlConnection conn = new MySqlConnection(MyMySql.connStr))
            {
                await conn.OpenAsync();
                try
                {
                    // Nếu sản phẩm trên shopee, tiki,... chưa có trên tbShopeeItem, tbShopeeModel, tbTikiItem
                    // khi vào thông tin chi tiết của sản phẩm trên sàn sẽ được insert vào db tương ứng.

                    // Nếu sản phẩm trên shopee, tiki đã có trên tbShopeeItem, tbShopeeModel, tbTikiItem
                    // nhưng trạng thái cũ là tắt (Status != 0) và giờ được bật (nên mới có đơn).
                    // Ta cần cập nhật lại.
                    await OrderMySql.UpdateStatusNormalOfTMDTItemConnectOut(order, conn);

                    await CommonProductSupporting.LoadMappingForCommonOrder(order, conn);
                }
                catch (Exception ex)
                {
                    MyLogger.GetInstance().Warn(ex.ToString());
                }
            }
            return JsonHelper.SerializeObject(order);
        }

        [HttpPost]
        public async Task<string> EnoughProductInOrder(string eType, string commonOrder)
        {
            if ((await AuthentAdministratorAsync()) == null)
            {
                return JsonConvert.SerializeObject(new MySqlResultState(EMySqlResultState.AUTHEN_FAIL, MySqlResultState.authenFailMessage));
            }

            MySqlResultState result = new MySqlResultState();
            CommonOrder order = null;
            try
            {
                order = JsonConvert.DeserializeObject<CommonOrder>(commonOrder);

                using (MySqlConnection conn = new MySqlConnection(MyMySql.connStr))
                {
                    await conn.OpenAsync();
                    EECommerceType eECommerceType = Common.GetEECommerceTypeFromString(eType);
                    if (eType == Common.eTiki)
                    {
                        // Lấy event để check trạng thái đơn hàng trên db là mới nhất
                        TikiPullEventService tikiPullEventService = new TikiPullEventService();
                        await tikiPullEventService.DoWork(conn);
                    }
                    
                    // Là đơn booking
                    if (order.isBooking)
                    {
                        TbEcommerceOrder tbEcommerceBookingLastest = await TikiMySql.GetLastestStatusOfECommerceBookingAsync(
                            order.bookingCode, eECommerceType, conn);
                        ECommerceOrderStatus oldStatus = (ECommerceOrderStatus)tbEcommerceBookingLastest.status;

                        ECommerceOrderStatus status = ECommerceOrderStatus.PACKED;

                        result = await TikiMySql.UpdateQuantityOfProductInWarehouseFromBookingConnectOutAsync(
                        order, status, 0, oldStatus,
                        EECommerceType.SHOPEE, conn);
                    }
                    else
                    {
                        // Nếu là đơn hỏa tốc, cập nhật trạng thái sang đã biết có đơn. Trạng thái này khả năng cao đã
                        // được cập nhật từ mini app viết mục đích nhắc có đơn hỏa tốc
                        if (order.isExpress)
                        {
                            await TikiMySql.UpdateStatusToKnownTbExpressOrderAsync(order.code, eECommerceType, conn);
                        }

                        TbEcommerceOrder tbEcommerceOrder = await TikiMySql.GetLastestStatusOfECommerceOrderAsync(
                            order.code, eECommerceType, conn);
                        ECommerceOrderStatus oldStatus = (ECommerceOrderStatus)tbEcommerceOrder.status;

                        ECommerceOrderStatus status = ECommerceOrderStatus.PACKED;
                        // Chuẩn bị đóng nhưng khách đã hủy đơn
                        if (status == ECommerceOrderStatus.PACKED && oldStatus == ECommerceOrderStatus.UNBOOKED)
                        {
                            result.State = EMySqlResultState.INVALID;
                            result.Message = "Đơn hàng đã bị hủy.";
                        }
                        else if (TikiMySql.IsNeedUpdateQuantityOfProductInWarehouseFromOrderStatus(status, oldStatus))
                        {
                            result = await TikiMySql.UpdateQuantityOfProductInWarehouseFromOrderConnectOutAsync(
                            order, status, 0, oldStatus, eECommerceType, conn);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Common.SetResultException(ex, result);
                return JsonConvert.SerializeObject(result);
            }
            return JsonConvert.SerializeObject(result);
        }

        [HttpPost]
        public async Task<string> ManualMinusQuantityOrder(string eType, string commonOrder)
        {
            if ((await AuthentAdministratorAsync()) == null)
            {
                return JsonConvert.SerializeObject(new MySqlResultState(EMySqlResultState.AUTHEN_FAIL, MySqlResultState.authenFailMessage));
            }

            MySqlResultState resultState = new MySqlResultState();
            CommonOrder order = null;
            EECommerceType eECommerceType = Common.GetEECommerceTypeFromString(eType);

            try
            {
                order = JsonConvert.DeserializeObject<CommonOrder>(commonOrder);

                await TikiMySql.UpdateOutputAndProductManualConnectOutAsync(order, eECommerceType, 1, resultState);
                if(resultState.State == EMySqlResultState.OK)
                {
                    // Cập nhật số lượng sản phẩm khác trên sàn SHOPEE, TIKI, LAZADA. Không quan tâm kết quả thành công hay không
                    await CommonProductSupporting.GetListNeedUpdateQuantityAndUpdate_CoreAsync();
                }
            }
            catch (Exception ex)
            {
                Common.SetResultException(ex, resultState);
            }
            return JsonConvert.SerializeObject(resultState);
        }

        [HttpPost]
        public async Task<string> ReturnedOrder(string eType, string commonOrder)
        {
            if ((await AuthentAdministratorAsync()) == null)
            {
                return JsonConvert.SerializeObject(new MySqlResultState(EMySqlResultState.AUTHEN_FAIL, MySqlResultState.authenFailMessage));
            }

            MySqlResultState result = new MySqlResultState();

            CommonOrder order = null;
            try
            {
                order = JsonConvert.DeserializeObject<CommonOrder>(commonOrder);

                EECommerceType eECommerceType = Common.GetEECommerceTypeFromString(eType);

                using (MySqlConnection conn = new MySqlConnection(MyMySql.connStr))
                {
                    await conn.OpenAsync();
                    string orderCode;
                    EOrderType isBooking = EOrderType.NORMAL;
                    // Là đơn booking
                    if (order.isBooking)
                    {
                        isBooking = EOrderType.BOOKING;
                        orderCode = order.bookingCode;
                        TbEcommerceOrder tbEcommerceBookingLastest = await TikiMySql.GetLastestStatusOfECommerceBookingAsync(
                            order.bookingCode, eECommerceType, conn);
                        ECommerceOrderStatus oldStatus = (ECommerceOrderStatus)tbEcommerceBookingLastest.status;

                        ECommerceOrderStatus status = ECommerceOrderStatus.RETURNED;

                        result = await TikiMySql.UpdateQuantityOfProductInWarehouseFromBookingConnectOutAsync(
                        order, status, 0, oldStatus,
                        EECommerceType.SHOPEE, conn);

                        if (result != null && result.myAnything == 1)
                        {
                            // Cập nhật số lượng sản phẩm khác trên sàn SHOPEE, TIKI, LAZADA. Không quan tâm kết quả thành công hay không
                            await CommonProductSupporting.GetListNeedUpdateQuantityAndUpdate_CoreAsync();
                        }
                    }
                    else
                    {
                        orderCode = order.code;
                        TbEcommerceOrder tbEcommerceOrder = await TikiMySql.GetLastestStatusOfECommerceOrderAsync(
                            order.code, eECommerceType, conn);
                        ECommerceOrderStatus oldStatus = (ECommerceOrderStatus)tbEcommerceOrder.status;

                        ECommerceOrderStatus status = ECommerceOrderStatus.RETURNED;
                        if (TikiMySql.IsNeedUpdateQuantityOfProductInWarehouseFromOrderStatus(status, oldStatus))
                        {
                            result = await TikiMySql.UpdateQuantityOfProductInWarehouseFromOrderConnectOutAsync(
                            order, status, 0, oldStatus, eECommerceType, conn);

                            if (result != null && result.myAnything == 1)
                            {
                                // Cập nhật số lượng sản phẩm khác trên sàn SHOPEE, TIKI, LAZADA. Không quan tâm kết quả thành công hay không
                                await CommonProductSupporting.GetListNeedUpdateQuantityAndUpdate_CoreAsync();
                            }
                        }
                    }

                    await ECommerceOrderReturnShopMySql.UpdateIsReturnAsync(orderCode,
                        eECommerceType,
                        isBooking,
                        EOrderReturnStatus.RETURNED,
                        conn);
                }
            }
            catch (Exception ex)
            {
                Common.SetResultException(ex, result);
            }
            return JsonConvert.SerializeObject(result);
        }

        /// <summary>
        /// Lưu ảnh/video item shopee vào item voibenho. Xóa ảnh/video của item voibenho nếu đã tồn tại
        /// Không xóa ảnh của model
        /// </summary>
        /// <param name="commonItem"></param>
        /// <param name="vbnItemId"></param>
        private void SaveShopeeItemMediaToVoiBeNhoItem(CommonItem commonItem, int vbnItemId)
        {
            string path = Common.GetAbsoluteItemMediaFolderPath(vbnItemId);
            if(path == null)
            {
                path = Common.CreateAbsoluteItemMediaFolderPath(vbnItemId);
            }
            else // Xóa ảnh/video của item voibenho nếu đã tồn tại. Không xóa ảnh của model
            {
                Common.DeleteAllMediaFileInclude320(path);
            }

            // Tải ảnh
            int i = 0;
            foreach(var s in commonItem.imageSrcList)
            {
                Common.DownloadImageAddWaterMarkAndReduce(s, Path.Combine(path, i.ToString() + ".jfif"), true);
                i++;
            }

            // Tải video nếu có
            if (!string.IsNullOrEmpty(commonItem.videoSrc))
            {
                Common.DownloadVideo(commonItem.videoSrc, Path.Combine(path, "0.mp4"));
            }
        }

        /// <summary>
        /// Từ model sản phẩm trên sàn Shopee sinh model trên web voibenho
        /// Nếu trên web voibenho chưa có item tương ứng ta sinh item trước rồi sinh model sau
        /// </summary>
        /// <param name="strCommonItem"> đối tượng commmon item dạng string json</param>
        /// <param name="shopeeModelId"> shopee model id của sản phẩm cần sinh trên web voibenho</param>
        /// <param name="pWMMappingModelId"> model id của sản phẩm mappin gtrên web voibenho.
        /// 0: nếu chưa tồn tại</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<string> ShopeeBornModelForVoiBeNho(string strCommonItem, long shopeeModelId, int pWMMappingModelId)
        {
            if ((await AuthentAdministratorAsync()) == null)
            {
                return JsonConvert.SerializeObject(new MySqlResultState(EMySqlResultState.AUTHEN_FAIL, MySqlResultState.authenFailMessage));
            }

            //CommonItem commonItem = JsonConvert.DeserializeObject<CommonItem>(strCommonItem);

            //// Check xem item đã được sinh ra trên voibenho
            //int itemId = 0;
            //itemId = await ItemModelMySql.GetItemIdFromNameAsync(commonItem.name);

            //// Chưa sinh item tương ứng trên web voibenho.
            //if (itemId <= 0)
            //{
            //    // Sinh item trên web voibenho
            //    int status = 0;
            //    if (commonItem.item_status == "NORMAL")
            //        status = 0;
            //    else
            //        status = 1;
            //    itemId = (int)await ItemModelMySql.AddItemAsync(commonItem.name, status, commonItem.detail);

            //    // Lưu ảnh vào thư mục \Media\Item\ItemId\
            //    SaveShopeeItemMediaToVoiBeNhoItem(commonItem, itemId);
            //}
            //else
            //{
            //    string path = Common.GetAbsoluteItemMediaFolderPath(itemId);
            //    if (path == null) // Chưa lưu image/video của item
            //    {
            //        SaveShopeeItemMediaToVoiBeNhoItem(commonItem, itemId);
            //    }
            //}

            //// Lấy được đối tượng common model shopee
            //CommonModel commonModel = null;
            //foreach(var m in commonItem.models)
            //{
            //    if(m.modelId == shopeeModelId)
            //    {
            //        commonModel = m;
            //        break;
            //    }
            //}

            //// Nếu model đã có trên voibenho, xóa dữ liệu ở tbMapping, tbpwmmappingother, tbModel
            //// Từ giá bìa, giá bán tính toán chiết khấu làm tròn , giá bán theo chiết khấu
            //float discount = 100 - commonModel.price * 100/ commonModel.market_price;
            //int price = (int)((100 - discount) * commonModel.market_price / 100);
            ////price = price / 1000 * 1000; // Lấy đơn vị tròn 1000 vnđ
            //MySqlResultState resultState = await ItemModelMySql.BornModelFromShopeeModelAsync(itemId, pWMMappingModelId,
            //    commonModel.name, 5, discount, price, commonModel.market_price, commonItem.itemId, commonModel.modelId);

            //if(resultState.State != EMySqlResultState.OK)
            //{
            //    return JsonConvert.SerializeObject(resultState);
            //}
            //// Xóa dữ liệu media cũ ở Media\Item\itemId\Model nếu có
            //Common.DeleteImageModelInclude320(itemId, pWMMappingModelId);

            //// Thêm dữ liệu media ở Media\Item\itemId\Model
            //// Lấy model Id
            //int newModelId = 0;
            //newModelId = resultState.myAnything;
            //// Thêm dữ liệu media  ở Media\Item\itemId\Model nếu có
            //{
            //    string path = Common.GetAbsoluteModelMediaFolderPath(itemId);
            //    if(path == null)
            //    {
            //        path = Common.CreateAbsoluteModelMediaFolderPath(itemId);
            //    }
            //    if (!string.IsNullOrEmpty(commonModel.imageSrc))
            //    {
            //        DownloadImageAddWaterMarkAndReduce(commonModel.imageSrc, Path.Combine(path,
            //            newModelId.ToString() + ".jfif"), false);
            //    }
            //}

            //// Insert dữ liệu cho tbMapping từ mapping của model shopee
            //if (commonModel.mapping.Count > 0)
            //{
            //    List<int> mappingOnlyProductId = new List<int>();
            //    List<int> mappingOnlyQuantity = new List<int>();

            //    foreach(var m in commonModel.mapping)
            //    {
            //        mappingOnlyProductId.Add(m.product.id);
            //        mappingOnlyQuantity.Add(m.quantity);
            //    }
            //    resultState = await ItemModelMySql.UpdateMappingAsync(newModelId, mappingOnlyProductId, mappingOnlyQuantity);
            //}

            MySqlResultState resultState = new MySqlResultState(EMySqlResultState.INVALID, "Chức năng đang được phát triển vì đã xóa bỏ cơ chế ItemModel. Vui lòng thử lại sau.");
            return JsonConvert.SerializeObject(resultState);
        }
        #endregion

        [HttpPost]
        public async Task<string> UpdateBookCoverPriceToEEcommerce(string strCommonItem)
        {
            MySqlResultState result = new MySqlResultState();

            try
            {
                using (MySqlConnection conn = new MySqlConnection(MyMySql.connStr))
                {
                    await conn.OpenAsync();

                    if ((await AuthentAdministratorConnectOutAsync(conn)) == null)
                    {
                        return JsonConvert.SerializeObject(new MySqlResultState(EMySqlResultState.AUTHEN_FAIL, MySqlResultState.authenFailMessage));
                    }

                    CommonItem commonItem = JsonConvert.DeserializeObject<CommonItem>(strCommonItem);

                    if (commonItem.eType != Common.eTiki)
                    {
                        result.State = EMySqlResultState.INVALID;
                        result.Message = "Hiện tại chức năng chỉ có với sàn TIKI.";
                    }

                    //// Lấy danh sách nhà phát hành, từ đó lấy được discount chung
                    //PublisherMySql publisherSqler = new PublisherMySql();
                    //List<Publisher> listPublisher = publisherSqler.GetListPublisherConnectOut(conn);

                    //// Lấy danh sách thuế phí
                    //TikiDealDiscountMySql tikiDealDiscountMySql = new TikiDealDiscountMySql();
                    //TaxAndFee taxAndFee = tikiDealDiscountMySql.GetTaxAndFee(Common.eTiki, conn);

                    //int salePrice = TikiDealDiscountController.CaculateSalePriceCoreFromCommonItem(
                    //    commonItem, listPublisher, taxAndFee);
                    int bookCoverPrice = commonItem.models[0].GetBookCoverPrice();

                    // Méo hiểu sao, update giá bìa luôn, response trả về ok nhưng check trên nhà bán thấy không được
                    // Nhưng khi cập nhật cao hơn giá bìa thì thành công
                    // Giải pháp: Cập nhật lần 1 cao hơn giá bìa, sau đó cập nhật về giá bìa
                    //TikiUpdateStock.TikiProductUpdatePrice((int)commonItem.itemId,
                    //    bookCoverPrice + 10000,
                    //    result);

                    //if (result.State == EMySqlResultState.OK)
                    //{
                    //    TikiUpdateStock.TikiProductUpdatePrice((int)commonItem.itemId,
                    //    bookCoverPrice + 10000,
                    //    result);
                    //}

                }
            }
            catch (Exception ex)
            {
                MyLogger.GetInstance().Error(ex.ToString());
            }

            return JsonConvert.SerializeObject(result);
        }

        public async Task<ActionResult> OrderStatistics()
        {
            if ((await AuthentAdministratorAsync()) == null)
                return View("~/Views/Administrator/Login.cshtml");

            return View();
        }

        // Lấy lịch sử đơn hàng
        [HttpPost]
        public async Task<string> GetOrderStatistics(int eType, int intervalDay)
        {
            List<TbEcommerceOrder> outputList = null;

            if ((await AuthentAdministratorAsync()) == null)
            {
                return JsonConvert.SerializeObject(new List<TbEcommerceOrder>());
            }

            try
            {
                using (MySqlConnection conn = new MySqlConnection(MyMySql.connStr))
                {
                    await conn.OpenAsync();
                    outputList = await TikiMySql.GetOrderStatisticsAsync(eType, intervalDay, conn);
                }
            }
            catch (Exception ex)
            {
                MyLogger.GetInstance().Warn(ex.ToString());
                outputList = new List<TbEcommerceOrder>();
            }
            return JsonConvert.SerializeObject(outputList);
        }

        public async Task<string> UpdateStatusItemOpposite(string eType, long itemId, string currentStatus)
        {
            if ((await AuthentAdministratorAsync()) == null)
            {
                return JsonConvert.SerializeObject(new MySqlResultState(EMySqlResultState.AUTHEN_FAIL, MySqlResultState.authenFailMessage));
            }

            MySqlResultState result = new MySqlResultState();
            try
            {
                if(eType == Common.eTiki)
                {
                    int id = (int)itemId;

                    // Lấy tồn kho, nếu bằng = 0 thì cho phép tắt bán sản phẩm trên sàn
                    using (MySqlConnection conn = new MySqlConnection(MyMySql.connStr))
                    {
                        await conn.OpenAsync();
                        int quantity =await ProductMySql.TikiGetQuantityOfOneItemModelConnectOutAsync(id, conn);
                        if(quantity != 0 && currentStatus == Common.tikiActive)
                        {
                            result.State = EMySqlResultState.INVALID;
                            result.Message = "Tồn kho lớn hơn 0, không cho phép tắt sản phẩm từ đây. Bạn có thẻ vào Tiki Seller tắt.";
                        }
                        else
                        {
                            TikiUpdateStock.TikiProductUpdateStatus(id, currentStatus == Common.tikiActive ? 0 : 1, result);
                            if(result.State == EMySqlResultState.OK)
                            {
                                // cập nhật trạng thái item
                                await TikiMySql.TikiUpdateStatusOfItemToDbConnectOutAsync(id, currentStatus == Common.tikiActive? 1: 0, conn);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MyLogger.GetInstance().Warn(ex.ToString());
                Common.SetResultException(ex, result);
            }
            return JsonConvert.SerializeObject(result);
        }

        [HttpGet]
        public async Task<string> UpdateQuantityPrice_SpecialPrice(string eType, long id)
        {
            if ((await AuthentAdministratorAsync()) == null)
            {
                return JsonConvert.SerializeObject(new MySqlResultState(EMySqlResultState.AUTHEN_FAIL, MySqlResultState.authenFailMessage));
            }

            MySqlResultState result = new MySqlResultState();
            if (eType == Common.eLazada)
            {
                try
                {
                    using (MySqlConnection conn = new MySqlConnection(MyMySql.connStr))
                    {
                        await conn.OpenAsync();
                        CommonItem item = await LazadaGetItemFromIdConnectOut(id, conn);
                        List<CommonItem> ls = new List<CommonItem>();

                        ls.Add(item);
                        LazadaProductSupporting.LazadaUpdateQuantityPrice_SpecialPrice_Core(ls, conn);

                    }
                }
                catch (Exception ex)
                {
                    Common.SetResultException(ex, result);
                }
            }
            if (eType == Common.eTikTok)
            {
                try
                {
                    using (MySqlConnection conn = new MySqlConnection(MyMySql.connStr))
                    {
                        await conn.OpenAsync();
                        CommonItem item = await TikTokGetItemFromIdConnectOut(id, conn);
                        List<CommonItem> ls = new List<CommonItem>();

                        ls.Add(item);
                        await TikTokProductSupporting.TikTokUpdatePrice(ls, conn);

                        await TikTokProductSupporting.TikTokUpdateQuantity(ls);
                    }
                }
                catch (Exception ex)
                {
                    Common.SetResultException(ex, result);
                }
            }
            else
            {
                result.State = EMySqlResultState.INVALID;
                result.Message = "Hiện tại chức năng chưa có với sàn " + eType;
            }


                return JsonConvert.SerializeObject(result);
        }

        #region Quản lý đơn hoàn trả

        /// <summary>
        /// Trang quản lý đơn hoàn trả về shop
        /// </summary>
        [HttpGet]
        public async Task<ActionResult> OrderReturnShop()
        {
            if ((await AuthentAdministratorAsync()) == null)
                return View("~/Views/Administrator/Login.cshtml");

            return View();
        }

        /// <summary>
        /// Lấy danh sách đơn hoàn trả
        /// </summary>
        [HttpPost]
        public async Task<string> GetOrderReturnShopList(int? isReturn = null)
        {
            if ((await AuthentAdministratorAsync()) == null)
            {
                return JsonConvert.SerializeObject(new MySqlResultState(EMySqlResultState.AUTHEN_FAIL, MySqlResultState.authenFailMessage));
            }

            List<ECommerceOrderReturnShop> list;

            if (isReturn.HasValue)
            {
                list = await ECommerceOrderReturnShopMySql.GetByIsReturnAsync(isReturn.Value);
            }
            else
            {
                list = await ECommerceOrderReturnShopMySql.GetAllAsync();
            }

            return JsonConvert.SerializeObject(list);
        }

        /// <summary>
        /// Cập nhật trạng thái hoàn trả
        /// </summary>
        [HttpPost]
        public async Task<string> UpdateOrderReturnStatus(int id, int isReturn)
        {
            if ((await AuthentAdministratorAsync()) == null)
            {
                return JsonConvert.SerializeObject(new MySqlResultState(EMySqlResultState.AUTHEN_FAIL, MySqlResultState.authenFailMessage));
            }

            MySqlResultState result = await ECommerceOrderReturnShopMySql.UpdateIsReturnByIdAsync(id, isReturn);
            return JsonConvert.SerializeObject(result);
        }

        #endregion
    }
}
