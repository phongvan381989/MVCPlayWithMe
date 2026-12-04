using ImageMagick;
using MVCPlayWithMe.Controllers.ProductSupporting;
using MVCPlayWithMe.General;
using MVCPlayWithMe.Models;
using MVCPlayWithMe.Models.Dev;
using MVCPlayWithMe.Models.Order;
using MVCPlayWithMe.Models.ProductModel;
using MVCPlayWithMe.OpenPlatform;
using MVCPlayWithMe.OpenPlatform.API.CassoInvoiceAPI;
using MVCPlayWithMe.OpenPlatform.API.LazadaAPI;
using MVCPlayWithMe.OpenPlatform.API.ShopeeAPI;
using MVCPlayWithMe.OpenPlatform.API.ShopeeAPI.ShopeeCreateProduct;
using MVCPlayWithMe.OpenPlatform.API.ShopeeAPI.ShopeeDiscount;
using MVCPlayWithMe.OpenPlatform.API.ShopeeAPI.ShopeeOrder;
using MVCPlayWithMe.OpenPlatform.API.ShopeeAPI.ShopeePayment;
using MVCPlayWithMe.OpenPlatform.API.ShopeeAPI.ShopeeProduct;
using MVCPlayWithMe.OpenPlatform.API.ShopeeAPI.ShopeeVoucher;
using MVCPlayWithMe.OpenPlatform.API.TikiAPI;
using MVCPlayWithMe.OpenPlatform.API.TikiAPI.Category;
using MVCPlayWithMe.OpenPlatform.API.TikiAPI.Event;
using MVCPlayWithMe.OpenPlatform.API.TikiAPI.Product;
using MVCPlayWithMe.OpenPlatform.API.TikTokShopAPI;
using MVCPlayWithMe.OpenPlatform.Model;
using MVCPlayWithMe.OpenPlatform.Model.CassoInvoiceApp;
using MVCPlayWithMe.OpenPlatform.Model.LazadaApp.LazadaOrder;
using MVCPlayWithMe.OpenPlatform.Model.LazadaApp.LazadaProduct;
using MVCPlayWithMe.OpenPlatform.Model.ShopeeApp.ShopeeCreateProduct;
using MVCPlayWithMe.OpenPlatform.Model.ShopeeApp.ShopeeDiscount;
using MVCPlayWithMe.OpenPlatform.Model.ShopeeApp.ShopeeOrder;
using MVCPlayWithMe.OpenPlatform.Model.ShopeeApp.ShopeePayment;
using MVCPlayWithMe.OpenPlatform.Model.ShopeeApp.ShopeeProduct;
using MVCPlayWithMe.OpenPlatform.Model.ShopeeApp.ShopeeVoucher;
using MVCPlayWithMe.OpenPlatform.Model.TikiApp.Product;
using MVCPlayWithMe.OpenPlatform.Model.TikTokApp.TikTokAuth;
using MVCPlayWithMe.OpenPlatform.Model.TikTokApp.TikTokOrder;
using MVCPlayWithMe.OpenPlatform.Model.TikTokApp.TikTokProduct;
using MySqlConnector;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using static MVCPlayWithMe.General.Common;
using static MVCPlayWithMe.OpenPlatform.CommonOpenPlatform;
using static MVCPlayWithMe.OpenPlatform.Model.TikiApp.Order.TikiOrderItemFilterByDate;

namespace MVCPlayWithMe.Controllers
{
    public class DevController : BasicController
    {
        // GET: Dev
        public async Task<ActionResult> Index()
        {
            if (await AuthentAdministratorAsync() == null)
            {
                return AuthenticationFail();
            }

            return View();
        }

        [HttpPost]
        public string CopyShopeeProductImageToProduct()
        {
            return string.Empty;
        }

        [HttpPost]
        public async Task<string> ShopeeSaveImageSourceOfItemAndModel()
        {
            if (await AuthentAdministratorAsync() == null)
            {
                return JsonConvert.SerializeObject(new MySqlResultState(EMySqlResultState.AUTHEN_FAIL, MySqlResultState.authenFailMessage));
            }

            MySqlResultState result = new MySqlResultState();
            List<CommonItem> lsCommonItem = new List<CommonItem>();

            try
            {
                using (MySqlConnection conn = new MySqlConnection(MyMySql.connStr))
                {
                    await conn.OpenAsync();
                    List<long> lsItem = await ShopeeMySql.GetForSaveImageSourceConnectOutAsync(conn);
                    foreach (var itemId in lsItem)
                    {
                        ShopeeGetItemBaseInfoItem pro =
                            await ShopeeGetItemBaseInfo.ShopeeProductGetItemBaseInfoFromIdAsync(itemId);
                        if (pro != null)
                        {
                            lsCommonItem.Add(await CommonItem.CommonItemFromShopeeGetItemBaseInfoItemAsync(pro));
                        }
                    }

                    await ShopeeMySql.UpdateImageSourceTotbShopeeItem_ModelConnectOutAsync(lsCommonItem, conn);
                }
            }
            catch (Exception ex)
            {
                Common.SetResultException(ex, result);
            }
            return JsonConvert.SerializeObject(result);
        }

        [HttpPost]
        public async Task<string> ShopeeGetBrandList(long categoryId)
        {
            if (await AuthentAdministratorAsync() == null)
            {
                return JsonConvert.SerializeObject(new MySqlResultState(EMySqlResultState.AUTHEN_FAIL, MySqlResultState.authenFailMessage));
            }

            MySqlResultState result = new MySqlResultState();
            try
            {
                using (MySqlConnection conn = new MySqlConnection(MyMySql.connStr))
                {
                    await conn.OpenAsync();
                    result = await ShopeeBrand.ShopeeGetBrandList(categoryId, conn);
                }
            }
            catch (Exception ex)
            {
                Common.SetResultException(ex, result);
            }
            return JsonConvert.SerializeObject(result);
        }

        [HttpPost]
        public async Task<string> ShopeeGetChannelList()
        {
            if (await AuthentAdministratorAsync() == null)
            {
                return JsonConvert.SerializeObject(new MySqlResultState(EMySqlResultState.AUTHEN_FAIL, MySqlResultState.authenFailMessage));
            }

            MySqlResultState result = new MySqlResultState();
            try
            {
                List<ShopeeLogisticInfo> ls = await ShopeeLogistic.GetLogisticInfoAsync(true);
                if (ls.Count == 0)
                {
                    result.State = EMySqlResultState.INVALID;
                    result.Message = "Không lấy được kênh vận chuyển.";
                }
            }
            catch (Exception ex)
            {
                Common.SetResultException(ex, result);
            }
            return JsonConvert.SerializeObject(result);
        }

        [HttpPost]
        public async Task<string> LazadaUpdateQuantityAll()
        {
            if (await AuthentAdministratorAsync() == null)
            {
                return JsonConvert.SerializeObject(new MySqlResultState(EMySqlResultState.AUTHEN_FAIL, MySqlResultState.authenFailMessage));
            }

            MySqlResultState result = new MySqlResultState();
            try
            {
                using (MySqlConnection conn = new MySqlConnection(MyMySql.connStr))
                {
                    await conn.OpenAsync();
                    List<CommonItem> ls = await LazadaMySql.LazadaGetItemOnDBAsync(conn);
                    await LazadaProductSupporting.LazadaUpdateQuantity_CoreAsync(ls);

                    // Lấy danh sách item cập nhật số lượng sai
                    List<CommonItem> failLs = new List<CommonItem>();
                    foreach (var item in ls)
                    {
                        foreach (var model in item.models)
                        {
                            if (!string.IsNullOrEmpty(model.whyUpdateFail))
                            {
                                failLs.Add(item);
                                break;
                            }
                        }
                        if (failLs.Count > 0 && failLs.Last().itemId == item.itemId)
                        {
                            break;
                        }
                    }

                    if (failLs.Count > 0)
                    {
                        result.State = EMySqlResultState.ERROR;
                        result.Message = "Có item cập nhật lỗi";
                        result.myJson = JsonConvert.SerializeObject(failLs);
                    }
                }
            }
            catch (Exception ex)
            {
                Common.SetResultException(ex, result);
            }
            return JsonConvert.SerializeObject(result);
        }

        // Cập nhật giá bìa price, và giá bán spacial_price tất cả sản phẩm
        [HttpPost]
        public async Task<string> LazadaUpdatePrice_SpecialPriceAll()
        {
            if (await AuthentAdministratorAsync() == null)
            {
                return JsonConvert.SerializeObject(new MySqlResultState(EMySqlResultState.AUTHEN_FAIL, MySqlResultState.authenFailMessage));
            }

            MySqlResultState result = new MySqlResultState();
            try
            {
                using (MySqlConnection conn = new MySqlConnection(MyMySql.connStr))
                {
                    await conn.OpenAsync();
                    List<CommonItem> ls = await LazadaMySql.LazadaGetItemOnDBAsync(conn);

                    await LazadaProductSupporting.LazadaUpdatePrice_SpecialPrice_Core(ls, conn);

                    // Lấy danh sách item cập nhật số lượng sai
                    List<CommonItem> failLs = new List<CommonItem>();
                    foreach (var item in ls)
                    {
                        foreach (var model in item.models)
                        {
                            if (!string.IsNullOrEmpty(model.whyUpdateFail))
                            {
                                failLs.Add(item);
                                break;
                            }
                        }
                        if (failLs.Count > 0 && failLs.Last().itemId == item.itemId)
                        {
                            break;
                        }
                    }

                    if (failLs.Count > 0)
                    {
                        result.State = EMySqlResultState.ERROR;
                        result.Message = "Có item cập nhật lỗi";
                        result.myJson = JsonConvert.SerializeObject(failLs);
                    }
                }
            }
            catch (Exception ex)
            {
                Common.SetResultException(ex, result);
            }
            return JsonConvert.SerializeObject(result);
        }

        [HttpPost]
        public async Task<string> LazadaGetCategoryTree()
        {
            if (await AuthentAdministratorAsync() == null)
            {
                return JsonConvert.SerializeObject(new MySqlResultState(EMySqlResultState.AUTHEN_FAIL, MySqlResultState.authenFailMessage));
            }

            MySqlResultState result = new MySqlResultState();
            try
            {
                await LazadaProductAPI.LazadaGetCategoryTreeAsync();
            }
            catch (Exception ex)
            {
                Common.SetResultException(ex, result);
            }
            return JsonConvert.SerializeObject(result);
        }

        [HttpPost]
        public async Task<string> LazadaGetCategoryAttributes(int categoryId)
        {
            if (await AuthentAdministratorAsync() == null)
            {
                return JsonConvert.SerializeObject(new MySqlResultState(EMySqlResultState.AUTHEN_FAIL, MySqlResultState.authenFailMessage));
            }

            MySqlResultState result = new MySqlResultState();
            try
            {
                await LazadaProductAPI.LazadaGetCategoryAttributesAsync(categoryId);
            }
            catch (Exception ex)
            {
                Common.SetResultException(ex, result);
            }
            return JsonConvert.SerializeObject(result);
        }

        [HttpPost]
        public async Task<string> LazadaGetBrandByPages()
        {
            if (await AuthentAdministratorAsync() == null)
            {
                return JsonConvert.SerializeObject(new MySqlResultState(EMySqlResultState.AUTHEN_FAIL, MySqlResultState.authenFailMessage));
            }

            MySqlResultState result = new MySqlResultState();
            try
            {
                Boolean isError = false;
                using (MySqlConnection conn = new MySqlConnection(MyMySql.connStr))
                {
                    await conn.OpenAsync();
                    isError = await LazadaProductAPI.LazadaGetBrandByPagesAsync(conn);
                }
                if (isError)
                {
                    result.State = EMySqlResultState.ERROR;
                    result.Message = "Có lỗi";
                }
            }
            catch (Exception ex)
            {
                Common.SetResultException(ex, result);
            }
            return JsonConvert.SerializeObject(result);
        }

        [HttpPost]
        public async Task<string> TikiSaveImageSourceOfItemAndModel()
        {
            if (await AuthentAdministratorAsync() == null)
            {
                return JsonConvert.SerializeObject(new MySqlResultState(EMySqlResultState.AUTHEN_FAIL, MySqlResultState.authenFailMessage));
            }

            MySqlResultState result = new MySqlResultState();
            List<CommonItem> lsCommonItem = new List<CommonItem>();
            try
            {
                using (MySqlConnection conn = new MySqlConnection(MyMySql.connStr))
                {
                    await conn.OpenAsync();
                    List<int> lsItemId = await TikiMySql.GetForSaveImageSourceConnectOutAsync(conn);

                    foreach (var itemId in lsItemId)
                    {
                        TikiProduct pro = await GetListProductTiki.GetProductFromOneShop(itemId);
                        if (pro == null)
                        {
                            continue;
                        }

                        lsCommonItem.Add(new CommonItem(pro));
                    }
                    await TikiMySql.UpdateImageSourceTotbTikiItemConnectOutAsync(lsCommonItem, conn);
                }
            }
            catch (Exception ex)
            {
                Common.SetResultException(ex, result);
            }
            return JsonConvert.SerializeObject(result);
        }

        [HttpPost]
        public async Task<string> TikiTestPullEvent()
        {
            if (await AuthentAdministratorAsync() == null)
            {
                return JsonConvert.SerializeObject(new MySqlResultState(EMySqlResultState.AUTHEN_FAIL, MySqlResultState.authenFailMessage));
            }

            MySqlResultState result = new MySqlResultState();

            //TikiPullEventService tikiPullEventService = new TikiPullEventService();
            //tikiPullEventService.DoWork();

            return JsonConvert.SerializeObject(result);
        }

        private async Task TikiTestSomething1()
        {
            //MySqlConnection conn = new MySqlConnection(MyMySql.connStr);
            //conn.Open();
            //CommonOrder commonOrder = new CommonOrder();
            //commonOrder.code = "ABCDEDFTest";
            //commonOrder.listItemId.Add(1000);
            //commonOrder.listItemId.Add(2000);

            //commonOrder.listModelId.Add(1);
            //commonOrder.listModelId.Add(2);

            //commonOrder.listQuantity.Add(1);
            //commonOrder.listQuantity.Add(1);

            //TikiMySql tikiSqler = new TikiMySql();
            //tikiSqler.InsertTbItemOfEcommerceOderAsync(commonOrder, EECommerceType.TIKI, conn);

            //tikiSqler.InsertTbItemOfEcommerceOderAsync(commonOrder, EECommerceType.SHOPEE, conn);

            //tikiSqler.UpdateCancelledStatusTbItemOfEcommerceOderAsync(commonOrder, EECommerceType.TIKI, conn);

            //tikiSqler.UpdateCancelledStatusTbItemOfEcommerceOderAsync(commonOrder, EECommerceType.SHOPEE, conn);
            //conn.Close();
        }
        private async Task RecursionGetCategoryOfTiki(int id,
            string parrentName,
            List<MVCPlayWithMe.OpenPlatform.Model.TikiApp.Category.TikiCategory> ls)
        {
            List<MVCPlayWithMe.OpenPlatform.Model.TikiApp.Category.TikiCategory> lsTem = await TikiCategoryAction.GetChildrenCategory(id);
            if (lsTem == null || lsTem.Count == 0)
            {
                return;
            }

            Thread.Sleep(1000);
            foreach (var category in lsTem)
            {
                if (category.is_primary == false)
                {
                    if (!string.IsNullOrWhiteSpace(parrentName))
                    {
                        category.name = parrentName + ">" + category.name;
                    }
                    RecursionGetCategoryOfTiki(category.id, category.name, ls);
                }
                else
                {
                    category.name = parrentName + ">" + category.name;
                    ls.Add(category);
                }
            }
        }

        // Lấy category của Tiki phục vụ đăng sản phẩm tự động cho sàn Tiki
        // NOTE: Gọi 1 lần DUY NHẤT TRONG ĐỜI, gọi lần sau dữ liệu sẽ bị duplicate
        private async Task GetCategoryOfTiki()
        {
            // id: 8322 - Tương ứng Category cụ tổ : Nhà Sách Tiki
            // Ta đi lấy đến đời thấp nhất: is_primary = true;
            //int greatFather = 8322;// "Nhà Sách Tiki"
            //int greatFather = 393;// "Sách thiếu nhi "
            int greatFather = 316; // "Sách tiếng Việt"
            List<MVCPlayWithMe.OpenPlatform.Model.TikiApp.Category.TikiCategory> ls =
                new List<MVCPlayWithMe.OpenPlatform.Model.TikiApp.Category.TikiCategory>();

            RecursionGetCategoryOfTiki(greatFather, "Sách tiếng Việt", ls);
            MyLogger.GetInstance().Info(JsonConvert.SerializeObject(ls));
            // Lưu db
            try
            {
                using (MySqlConnection conn = new MySqlConnection(MyMySql.connStr))
                {
                    await conn.OpenAsync();
                    await TikiMySql.InsertTbTikiCategoryAsync(ls, conn);
                }
            }
            catch (Exception ex)
            {
                MyLogger.GetInstance().Warn(ex.ToString());
            }
        }

        // NOTE: Gọi 1 lần DUY NHẤT TRONG ĐỜI, gọi lần sau dữ liệu sẽ bị duplicate =>NOTE:
        // fix bằng cách xóa dữ liệu trong bảng tbTikiAttributeOfCategory nếu có trước khi insert
        private async Task<MySqlResultState> InsertData_AttributeOfCategory()
        {
            MySqlResultState result = new MySqlResultState();
            // Lấy danh sách category id
            List<int> categoryIdList = new List<int>();
            try
            {
                using (MySqlConnection conn = new MySqlConnection(MyMySql.connStr))
                {
                    await conn.OpenAsync();
                    categoryIdList = await TikiMySql.GetCatetoryIdListAsync(conn);

                    List<MVCPlayWithMe.OpenPlatform.Model.TikiApp.Category.TikiAttribute> attributeListGeneral =
    new List<MVCPlayWithMe.OpenPlatform.Model.TikiApp.Category.TikiAttribute>();
                    foreach (var categoryId in categoryIdList)
                    {
                        // Lấy attribute mà category có thể có
                        List<MVCPlayWithMe.OpenPlatform.Model.TikiApp.Category.TikiAttribute> attributeList =
                            await TikiCategoryAction.GetAttributeOfCategory(categoryId);

                        Thread.Sleep(1000);
                        foreach (var attr in attributeList)
                        {
                            // Lấy những attribute thỏa mãn "is_required": true
                            if (attr.is_required)
                            {
                                attr.category_id = categoryId;
                                attributeListGeneral.Add(attr);
                            }
                        }
                    }

                    // Xóa dữ liệu trong bảng tbTikiAttributeOfCategory nếu có trước khi insert
                    await TikiMySql.DeleteAllTikiAttributesOfCategoryAsync(conn);

                    // Lưu vào db
                    await TikiMySql.InsertTikiAttributesOfCategoryAsync(attributeListGeneral, conn);
                }
            }
            catch (Exception ex)
            {
                Common.SetResultException(ex, result);
            }
            return result;
        }

        // Từ category sản phẩm trên tiki đã mapping với sản phẩm trong kho,
        // ta cập nhật category Id sản phẩm trong kho
        private async Task UpdateCategoryIdOfProductAsync()
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(MyMySql.connStr))
                {
                    await conn.OpenAsync();
                    List<int> listProId = new List<int>();
                    // Lấy id sản phẩm trong kho chưa có category Id (-1), trạng thái bình thường
                    {
                        using (MySqlCommand cmd = new MySqlCommand(
                        @"SELECT Id FROM webplaywithme.tbproducts WHERE CategoryId = -1 AND Status <> 2 ORDER BY Id;",
                    conn))
                        {
                            cmd.CommandType = CommandType.Text;
                            using (MySqlDataReader rdr = (MySqlDataReader)await cmd.ExecuteReaderAsync())
                            {
                                int idOrdinal = rdr.GetOrdinal("Id");
                                while (await rdr.ReadAsync())
                                {
                                    listProId.Add(rdr.GetInt32(idOrdinal));
                                }
                            }
                        }
                    }

                    List<int> listTikiCategoryId = new List<int>();
                    // Lấy tiki category Id
                    {
                        using (MySqlCommand cmd = new MySqlCommand(
                        @"SELECT TikiCategoryId FROM webplaywithme.tbcategory;",
                    conn))
                        {
                            cmd.CommandType = CommandType.Text;
                            using (MySqlDataReader rdr = (MySqlDataReader)await cmd.ExecuteReaderAsync())
                            {
                                int tikiCategoryIdOrdinal = rdr.GetOrdinal("TikiCategoryId");
                                while (await rdr.ReadAsync())
                                {
                                    listTikiCategoryId.Add(rdr.GetInt32(tikiCategoryIdOrdinal));
                                }
                            }
                        }
                    }

                    int count = 0;
                    while (listProId.Count > 0 && count <= 1000)
                    {
                        count++;
                        // Lấy id sản phẩm trên tiki trạng thái bình thường / đã tắt, đã mapping và danh sách id sản phẩm trong kho
                        // được mapping
                        int tikiId = 0;
                        List<int> listProIdMapping = new List<int>();
                        {
                            using (MySqlCommand cmd = new MySqlCommand(
                            @"SELECT tbtikiitem.TikiId, tbtikimapping.ProductId
                            FROM  tbtikiitem LEFT JOIN tbtikimapping ON tbtikiitem.Id = tbtikimapping.TikiItemId
                            WHERE tbtikiitem.Id =
                            (
	                            SELECT tbtikiitem.Id
	                            FROM tbtikimapping LEFT JOIN tbtikiitem ON tbtikimapping.TikiItemId = tbtikiitem.Id
	                            WHERE tbtikimapping.ProductId = @inProductId AND tbtikiitem.Status = 1 LIMIT 1
                            ) ORDER BY tbtikimapping.ProductId;",
                        conn))
                            {
                                cmd.CommandType = CommandType.Text;
                                cmd.Parameters.AddWithValue("@inProductId", listProId[0]);
                                using (MySqlDataReader rdr = (MySqlDataReader)await cmd.ExecuteReaderAsync())
                                {
                                    int tikiIdOrdinal = rdr.GetOrdinal("TikiId");
                                    int productIdOrdinal = rdr.GetOrdinal("ProductId");
                                    while (await rdr.ReadAsync())
                                    {
                                        if (tikiId == 0)
                                        {
                                            tikiId = rdr.GetInt32(tikiIdOrdinal);
                                        }
                                        listProIdMapping.Add(rdr.GetInt32(productIdOrdinal));
                                    }
                                }
                            }
                        }

                        // Từ tikiId lấy được category id của sản phẩm trên sàn tiki trong chi tiết sản phẩm
                        TikiProduct pro = await GetListProductTiki.GetProductFromOneShop(tikiId);
                        int tikiCategoryIdTemp = 0;
                        if (pro == null)
                        {
                            listProId.RemoveAt(0);
                        }
                        else
                        {
                            foreach (var cat in pro.categories)
                            {
                                if (listTikiCategoryId.Contains(cat.id))
                                {
                                    tikiCategoryIdTemp = cat.id;
                                    break;
                                }
                            }
                        }

                        // Cập nhật categoryId của tbProducts từ id sản phẩm và TikiCategoryId trong tbCategory
                        {
                            using (MySqlCommand cmd = new MySqlCommand(
                            @"st_tbProducts_Update_CategoryId_From_TikiCategoryId", conn))
                            {
                                cmd.CommandType = CommandType.StoredProcedure;
                                cmd.Parameters.AddWithValue("@in_productId", 0);
                                cmd.Parameters.AddWithValue("@in_tikicategoryId", tikiCategoryIdTemp);
                                foreach (var proId in listProIdMapping)
                                {
                                    cmd.Parameters["@in_productId"].Value = proId;
                                    await cmd.ExecuteNonQueryAsync();
                                    // Loại bỏ sản phẩm ra khỏi list chờ cập nhật
                                    listProId.Remove(proId);
                                }
                            }
                        }
                        }
                }
            }
            catch (Exception ex)
            {
                MyLogger.GetInstance().Warn(ex.ToString());
            }
        }

        // Thêm mới SellerSku sản phẩm của Lazada
        private async Task<string> LazadaInsertSellerSkuAsync()
        {
            MySqlResultState result = new MySqlResultState();
            List<LazadaProduct> ls = await LazadaProductAPI.GetProductAll();
            try
            {
                using (MySqlConnection conn = new MySqlConnection(MyMySql.connStr))
                {
                    await conn.OpenAsync();
                    using (MySqlCommand cmd = new MySqlCommand(
                        @"UPDATE tb_lazada_model SET SellerSku = @inSellerSku WHERE TMDTLazadaModelId = @inTMDTLazadaModelId;",
                    conn))
                    {
                        cmd.CommandType = CommandType.Text;
                        cmd.Parameters.AddWithValue("@inSellerSku", "");
                        cmd.Parameters.AddWithValue("@inTMDTLazadaModelId", 0L);
                        foreach (var pro in ls)
                        {
                            foreach (var sku in pro.skus)
                            {
                                cmd.Parameters[0].Value = sku.SellerSku;
                                cmd.Parameters[1].Value = sku.SkuId;
                                await cmd.ExecuteNonQueryAsync();
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Common.SetResultException(ex, result);
            }
            return JsonConvert.SerializeObject(result);
        }

        private async Task LazadaUpdatePrice_SalePrice()
        {
            using (MySqlConnection conn = new MySqlConnection(MyMySql.connStr))
            {
                await conn.OpenAsync();
                List<CommonItem> ls = await LazadaMySql.LazadaGetItemOnDBAsync(conn);
                foreach (var item in ls)
                {
                    if (item.itemId == 3015755086)
                    {
                        List<CommonItem> lsTemp = new List<CommonItem>();
                        lsTemp.Add(item);
                        LazadaProductSupporting.LazadaUpdatePrice_SpecialPrice_Core(lsTemp, conn);
                    }
                }
            }
        }

        public async Task<string> GetListOrderLazada(int fromTo, int orderStatus)
        {
            List<CommonOrder> lsCommonOrder = new List<CommonOrder>();
            if (await AuthentAdministratorAsync() == null)
            {
                return JsonConvert.SerializeObject(lsCommonOrder);
            }
            CommonOrderStatus eOrderStatus = (CommonOrderStatus)orderStatus;

            // Lấy đơn hàng của Lazada
            DateTime time_from, time_to;
            time_from = DateTime.Now;
            time_to = DateTime.Now;
            if ((EnumOrderItemFilterByDate)fromTo == EnumOrderItemFilterByDate.today)
                time_from = time_to.AddDays(-1);
            else if ((EnumOrderItemFilterByDate)fromTo == EnumOrderItemFilterByDate.last7days)
                time_from = time_to.AddDays(-7);
            else if ((EnumOrderItemFilterByDate)fromTo == EnumOrderItemFilterByDate.last30days)
                time_from = time_to.AddDays(-30);

            // Lấy đơn hàng của lazada
            List<LazadaOrder> lsOrderLazadaFullInfo = null;
            if (eOrderStatus == CommonOrderStatus.CANCELLED)
            {
                // Lazada
                lsOrderLazadaFullInfo = await LazadaOrderAPI.LazadaGetOrdersDetailCanceledAsync(time_from);
            }
            else if (eOrderStatus == CommonOrderStatus.READY_TO_SHIP_PROCESSED)
            {
                // Lazada
                lsOrderLazadaFullInfo = await LazadaOrderAPI.LazadaGetOrdersDetailReadyToShipAsync(time_from);
            }
            else
            {
                // Lazada
                lsOrderLazadaFullInfo = await LazadaOrderAPI.LazadaGetOrdersDetailAllAsync(time_from);
            }

            // Lazada
            foreach (var order in lsOrderLazadaFullInfo)
            {
                lsCommonOrder.Add(new CommonOrder(order));
            }
            return JsonConvert.SerializeObject(lsCommonOrder);
        }

        [HttpPost]
        public async Task<string> TikiTestSomething()
        {
            if (await AuthentAdministratorAsync() == null)
            {
                return JsonConvert.SerializeObject(new MySqlResultState(EMySqlResultState.AUTHEN_FAIL, MySqlResultState.authenFailMessage));
            }

            MySqlResultState result = new MySqlResultState();

            //ShopeeGetAttributeTreeResponseHTTP response =
            //    ShopeeCategory.ShopeeGetAttributeTreeOfCategory(101541);

            //Boolean isOK = LazadaProductAPI.UpdateQuantity();
            //List<LazadaOrder> orders = LazadaOrderAPI.LazadaGetOrders(DateTime.Now.AddDays(-100), null);
            //List<LazadaOrderItem> orderItems = LazadaOrderAPI.GetOrderItems(513278818272637);


            //List<LazadaUploadImage> images = new List<LazadaUploadImage>();
            //LazadaUploadImage image = LazadaProductAPI.LazadaUploadImage(@"C:\Users\phong\OneDrive\Desktop\ProductImageTemp\0.png");
            //if(image != null)
            //{
            //    images.Add(image);
            //}
            //LazadaMySql lazadaSQLer = new LazadaMySql();
            //using (MySqlConnection conn = new MySqlConnection(MyMySql.connStr))
            //{
            //    conn.Open();
            //    lazadaSQLer.InserttbLazadaMediaSpace(1234, 0, 0, images, conn);
            //}
            //LazadaProductAPI.LazadaCreateProductTest();

            //GetListOrderLazada(2, 0);

            //DateTime now = DateTime.Now;
            //ShopeeGetBookingDetail.ShopeeOrderGetBookingDetailAll(
            //    now.AddDays(-14),
            //    now,
            //    ShopeeOrderStatus.shopeeBookingStatusArray[(int)ShopeeOrderStatus.EnumShopeeBookingStatus.ALL],
            //    null);

            //Common.ExtractFirstFrame(Common.absoluteForCreateMediaFolderPath + "test.mp4",
            //    Common.absoluteForCreateMediaFolderPath + "1.jpg");

            //Common.DownloadVideoAndSaveWithNameNotExtention("https://down-bs-sg.vod.susercontent.com/api/v4/11110105/mms/vn-11110105-6khw6-m29dapkxu0tu36.16000081730883931.mp4",
            //    Common.absoluteForCreateMediaFolderPath + "0");

            //LazadaProductAPI.LazadaGetVideoQuota();

            //using (MySqlConnection conn = new MySqlConnection(MyMySql.connStr))
            //{
            //    conn.Open();
            //    await LazadaProductAPI.LazadaUploadVideo("Sách vải lalala baby", Common.absoluteForCreateMediaFolderPath + "0.mp4", conn);
            //}

            //string md5Hash = Common.CalculateMd5FileHash(Common.absoluteForCreateMediaFolderPath + "videoThumbnail.jpg");

            //await Common.DownloadVideo(
            //    "https://down-zl-sg.vod.susercontent.com/api/v4/11110105/mms/vn-11110105-6khw6-m29dapkxu0tu36.16000081730883931.mp4",
            //    Common.absoluteForCreateMediaFolderPath + "/0.mp4");

            //using (MySqlConnection conn = new MySqlConnection(MyMySql.connStr))
            //{
            //    await conn.OpenAsync();
            //    result = await LazadaProductAPI.LazadaUploadVideoAsync(
            //        "Ehon Buồn ngủ", @"C:\Users\phong\TUNM\Works\WebPlayWithMe\MVCPlayWithMe\MVCPlayWithMe\Media\Temporary\ForCreate\0.mp4",
            //        conn);
            //}

            //using (MySqlConnection conn = new MySqlConnection(MyMySql.connStr))
            //{
            //    await conn.OpenAsync();
            //    await VBNProductSupporting.VBNGetListNeedUpdateQuantityAndUpdateAsync(conn);
            //}

            //result = await CommonCassoInvoiceAPI.GetAndSaveAccessTokenAsync();
            //01a16e8b-96f0-7be7-ab7b-8b99b7f34083
            //result.myJson = await CommonCassoInvoiceAPI.GetInvoiceByIdAsync("01a16e8b-96a2-73cc-9d51-010be0ccb8dc");

            //await ECommerceOrderCheckInvoiceMySql.InsertOrIgnoreAsync("Test Shopee 1",
            //    (int)EECommerceType.SHOPEE);
            //await ECommerceOrderCheckInvoiceMySql.InsertOrIgnoreAsync("Test Tiki 2",
            //    (int)EECommerceType.TIKI);
            //await OrderMySql.GetListCommonOrderByDateTime_StatusAsync(DateTime.Now.AddDays(-30), CommonOrderStatus.ALL);

            //await TikTokShopOrderAPI.GetOrderPriceDetailsAsync("587198786900756145");
            //await TikTokShopOrderAPI.GetOrderDetailAsync("587198786900756145");
            //var tikTokProducts = await TikTokShopProductAPI.GetProductsByCreateTimeAsync(TikTokProductTimeRange.ThirtyDays);
            //var tiktokProduct = await TikTokShopProductAPI.GetProductDetailAsync("1738501933969933344");
            //ShopeeDiscountDetail voucherDetail = await ShopeeGetDiscount.ShopeeDiscountGetDiscountAllAsync(473094649622782);
            ShopeeEscrowDetail escrowDetail = await ShopeeGetEscrowDetail.ShopeePaymentGetEscrowDetailAsync("26112570NBTQWH");//("261121UPHRD1QC");

            return JsonConvert.SerializeObject(result);
        }

        [HttpPost]
        [ValidateInput(false)]
        public async Task<string> TikiTestSomethingWithParameter(string str)
        {
            if (await AuthentAdministratorAsync() == null)
            {
                return JsonConvert.SerializeObject(new MySqlResultState(EMySqlResultState.AUTHEN_FAIL, MySqlResultState.authenFailMessage));
            }

            MySqlResultState result = new MySqlResultState();
            try
            {
                if (string.IsNullOrEmpty(str))
                {
                    result.State = EMySqlResultState.EMPTY;
                    result.Message = "Tham số rỗng";
                    return JsonConvert.SerializeObject(result);
                }

                //ItemForCreate item = JsonConvert.DeserializeObject<ItemForCreate>(str, Common.jsonSerializersettings);

                //ProductController proController = new ProductController();
                //result = await proController.LazadaCreateItemFromOther(item);


            }
            catch (Exception ex)
            {
                Common.SetResultException(ex, result);
            }
            return JsonConvert.SerializeObject(result);
        }

        // Khi mở địa chỉ kho mới, tắt kho cũ, tồn kho sản phẩm trên sàn về 0. Ta cần cập nhật số lượng.
        [HttpPost]
        [ValidateInput(false)]
        public async Task<string> TikiChangeQuantityWhenSetupOtherWarehouse()
        {
            if (await AuthentAdministratorAsync() == null)
            {
                return JsonConvert.SerializeObject(new MySqlResultState(EMySqlResultState.AUTHEN_FAIL, MySqlResultState.authenFailMessage));
            }

            MySqlResultState result = new MySqlResultState();
            try
            {
                using (MySqlConnection conn = new MySqlConnection(MyMySql.connStr))
                {
                    await conn.OpenAsync();
                    List<CommonItem> listCommonItem = await TikiMySql.TikiGetListAllUpdateQuantityConnectOutAsync(conn);
                    foreach (var commonItem in listCommonItem)
                    {
                        await TikiProductSupporting.TikiUpdateQuantityOfOneItemAsync(commonItem);
                        await Task.Delay(500);
                    }
                }
            }
            catch (Exception ex)
            {
                Common.SetResultException(ex, result);
            }
            return JsonConvert.SerializeObject(result);
        }

        [HttpPost]
        public async Task<string> TikiInsertAttributeOfCategory()
        {
            if (await AuthentAdministratorAsync() == null)
            {
                return JsonConvert.SerializeObject(new MySqlResultState(EMySqlResultState.AUTHEN_FAIL, MySqlResultState.authenFailMessage));
            }

            MySqlResultState result = new MySqlResultState();
            result = await InsertData_AttributeOfCategory();

            return JsonConvert.SerializeObject(result);
        }

        ///// <summary>
        //// Hàm chỉ gọi 1 lần trong đời do thư mục ảnh chưa được add logo, thêm phiên bản thu nhỏ 320
        /////
        ///// </summary>
        ///// <returns></returns>
        //[HttpPost]
        //public string AddWaterMarkAllExistImage()
        //{
        //    //MyLogger.GetInstance().Debug("AddWaterMarkAllExistImage CALL");
        //    MySqlResultState rss = new MySqlResultState();
        //    if (AuthentAdministrator() == null)
        //    {
        //        rss.State = EMySqlResultState.AUTHEN_FAIL;
        //        rss.Message = "Xác thực thất bại.";
        //        return JsonConvert.SerializeObject(rss);
        //    }

        //    // Thư mục Media\Item
        //    Common.AddWatermark_DeleteOriginalImageFunc_ReduceSize_Folder(
        //        System.Web.HttpContext.Current.Server.MapPath(Common.ItemMediaFolderPath));

        //    // Thư mục Media\Product
        //    Common.AddWatermark_DeleteOriginalImageFunc_ReduceSize_Folder(
        //        System.Web.HttpContext.Current.Server.MapPath(Common.ProductMediaFolderPath));
        //    return JsonConvert.SerializeObject(rss);
        //}

        [HttpPost]
        public async Task<string> DeleteDuplicateDataOftbShopeeModel()
        {
            if (await AuthentAdministratorAsync() == null)
            {
                return JsonConvert.SerializeObject(new MySqlResultState(EMySqlResultState.AUTHEN_FAIL, MySqlResultState.authenFailMessage));
            }

            return JsonConvert.SerializeObject(await DevMySql.DeleteDuplicateDataOftbShopeeModel());
        }

        [HttpPost]
        public async Task<string> ShopeeGetAuthorizationURL()
        {
            MySqlResultState result = new MySqlResultState();
            if (await AuthentAdministratorAsync() == null)
            {
                return JsonConvert.SerializeObject(new MySqlResultState(EMySqlResultState.AUTHEN_FAIL, MySqlResultState.authenFailMessage));
            }

            result.Message = CommonShopeeAPI.ShopeeGenerateAuthPartnerUrl();

            return JsonConvert.SerializeObject(result);
        }

        [HttpPost]
        public async Task<string> ShopeeSaveLivePartnerKey(string key)
        {
            if (await AuthentAdministratorAsync() == null)
            {
                return JsonConvert.SerializeObject(new MySqlResultState(EMySqlResultState.AUTHEN_FAIL, MySqlResultState.authenFailMessage));
            }

            MySqlResultState result = await CommonShopeeAPI.ShopeeSaveLivePartnerKeyAsync(key);

            return JsonConvert.SerializeObject(result);
        }

        [HttpPost]
        public async Task<string> ShopeeSaveCode(string code)
        {
            MySqlResultState result = new MySqlResultState();

            if (await AuthentAdministratorAsync() == null)
            {
                return JsonConvert.SerializeObject(new MySqlResultState(EMySqlResultState.AUTHEN_FAIL, MySqlResultState.authenFailMessage));
            }
            result = await CommonShopeeAPI.ShopeeSaveCode(code);

            return JsonConvert.SerializeObject(result);
        }

        [HttpPost]
        public async Task<string> ShopeeGetTokenShopLevelAfterAuthorization()
        {
            MySqlResultState result = new MySqlResultState();
            if (await AuthentAdministratorAsync() == null)
            {
                return JsonConvert.SerializeObject(new MySqlResultState(EMySqlResultState.AUTHEN_FAIL, MySqlResultState.authenFailMessage));
            }

            if (await CommonShopeeAPI.ShopeeGetTokenShopLevelAsync() == null)
            {
                result.State = EMySqlResultState.ERROR;
            }

            return JsonConvert.SerializeObject(result);
        }

        [HttpPost]
        public async Task<string> LazadaGetAccessTokenFromCodeForFirst(string code)
        {
            MySqlResultState result = new MySqlResultState();

            if (await AuthentAdministratorAsync() == null)
            {
                return JsonConvert.SerializeObject(new MySqlResultState(EMySqlResultState.AUTHEN_FAIL, MySqlResultState.authenFailMessage));
            }
            Boolean isOk =await LazadaAuthenAPI.LazadaAuthTokenCreateAndSaveDBAsync(code);
            if (!isOk)
            {
                result.State = EMySqlResultState.ERROR;
            }

            return JsonConvert.SerializeObject(result);
        }

        [HttpPost]
        public async Task<string> LazadaRefreshAccessToken()
        {
            MySqlResultState result = new MySqlResultState();
            if (await AuthentAdministratorAsync() == null)
            {
                return JsonConvert.SerializeObject(new MySqlResultState(EMySqlResultState.AUTHEN_FAIL, MySqlResultState.authenFailMessage));
            }

            Boolean isOk = await LazadaAuthenAPI.LazadaAuthTokenRefreshAsync();
            if (!isOk)
            {
                result.State = EMySqlResultState.ERROR;
            }

            return JsonConvert.SerializeObject(result);
        }

        /// <summary>
        /// Sinh file sitemap.xml tĩnh từ danh sách sản phẩm trong DB
        /// Chạy manual hoặc tự động mỗi ngày lúc 4h sáng
        /// </summary>
        [HttpPost]
        public async Task<string> GenerateSitemap()
        {
            MySqlResultState result = new MySqlResultState();
            if (await AuthentAdministratorAsync() == null)
            {
                return JsonConvert.SerializeObject(new MySqlResultState(EMySqlResultState.AUTHEN_FAIL, MySqlResultState.authenFailMessage));
            }

            try
            {
                string sitemapPath = Server.MapPath("~/sitemap.xml");
                int productCount = await GenerateSitemapBackground(sitemapPath);

                result.Message = "Đã sinh sitemap.xml với " + productCount + " sản phẩm";
                MyLogger.GetInstance().Info("Generated sitemap.xml with " + productCount + " products");
            }
            catch (Exception ex)
            {
                result.State = EMySqlResultState.ERROR;
                result.Message = "Lỗi: " + ex.Message;
                MyLogger.GetInstance().Error("Error generating sitemap: " + ex.ToString());
            }

            return JsonConvert.SerializeObject(result);
        }

        /// <summary>
        /// Static method để generate sitemap - gọi từ background thread
        /// </summary>
        public static async Task<int> GenerateSitemapBackground(string sitemapPath)
        {
            int productCount = 0;

            using (MySqlConnection conn = new MySqlConnection(MyMySql.connStr))
            {
                await conn.OpenAsync();

                // Lấy danh sách sản phẩm đang kinh doanh (Status = 0)
                List<(int id, string name, DateTime? updatedDate)> products = new List<(int, string, DateTime?)>();

                string query = "SELECT Id, Name, UpdatedDate FROM tb_san_pham WHERE Status = 0 ORDER BY Id";
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                using (MySqlDataReader rdr = await cmd.ExecuteReaderAsync())
                {
                    int idIndex = rdr.GetOrdinal("Id");
                    int nameIndex = rdr.GetOrdinal("Name");
                    int updatedDateIndex = rdr.GetOrdinal("UpdatedDate");
                    while (await rdr.ReadAsync())
                    {
                        int id = rdr.GetInt32(idIndex);
                        string name = MyMySql.GetString(rdr, nameIndex);
                        DateTime? updatedDate = MyMySql.GetDateTime(rdr, updatedDateIndex);
                        products.Add((id, name, updatedDate));
                    }
                }

                productCount = products.Count;

                // Tạo XML sitemap
                string baseUrl = Common.httpsVoiBeNho;
                StringBuilder xml = new StringBuilder();
                xml.AppendLine("<?xml version=\"1.0\" encoding=\"utf-8\"?>");
                xml.AppendLine("<urlset xmlns=\"http://www.sitemaps.org/schemas/sitemap/0.9\">");

                // Trang chủ (hiện tại = /Home/Search không tham số, nội dung tĩnh)
                xml.AppendLine("  <url>");
                xml.AppendLine("    <loc>" + baseUrl + "/</loc>");
                // Không có <lastmod> vì trang chủ ít thay đổi → Google tự quyết định crawl
                xml.AppendLine("    <changefreq>monthly</changefreq>");
                xml.AppendLine("    <priority>1.0</priority>");
                xml.AppendLine("  </url>");

                // Các trang chính sách
                string[] policyPages = new[]
                {
                    "InforCustomerPolicy",
                    "GuaranteePolicy",
                    "ReturnRefundPolicy",
                    "CheckPolicy",
                    "ComplaintPolicy",
                    "PayPolicy",
                    "OrderPolicy",
                    "ObligationPolicy",
                    "TransportPolicy",
                    "IntroducePolicy"
                };

                foreach (string policyPage in policyPages)
                {
                    xml.AppendLine("  <url>");
                    xml.AppendLine("    <loc>" + baseUrl + "/Policy/" + policyPage + "</loc>");
                    xml.AppendLine("    <lastmod>2026-09-01</lastmod>");
                    xml.AppendLine("    <changefreq>monthly</changefreq>");
                    xml.AppendLine("    <priority>0.6</priority>");
                    xml.AppendLine("  </url>");
                }

                // Chi tiết từng sản phẩm
                foreach (var product in products)
                {
                    if (!string.IsNullOrWhiteSpace(product.name))
                    {
                        string slugId = Common.GenerateSlugId(product.name, product.id);
                        string lastmod = product.updatedDate?.ToString("yyyy-MM-dd") ?? DateTime.Now.ToString("yyyy-MM-dd");

                        xml.AppendLine("  <url>");
                        xml.AppendLine("    <loc>" + baseUrl + "/San-Pham/" + System.Web.HttpUtility.UrlPathEncode(slugId) + "</loc>");
                        xml.AppendLine("    <lastmod>" + lastmod + "</lastmod>");
                        xml.AppendLine("    <changefreq>weekly</changefreq>");
                        xml.AppendLine("    <priority>0.8</priority>");
                        xml.AppendLine("  </url>");
                    }
                }

                xml.AppendLine("</urlset>");

                // Lưu file vào root folder
                System.IO.File.WriteAllText(sitemapPath, xml.ToString(), Encoding.UTF8);
            }

            return productCount;
        }

        /// <summary>
        /// Populate Slug cho tbcategory và tbpublisher
        /// URL: /Dev/PopulateSlugs
        /// Chạy 1 lần để migrate existing data
        /// </summary>
        [HttpPost]
        public async Task<string> PopulateSlugs()
        {
            if (await AuthentAdministratorAsync() == null)
            {
                return JsonConvert.SerializeObject(new MySqlResultState(EMySqlResultState.AUTHEN_FAIL, MySqlResultState.authenFailMessage));
            }

            MySqlResultState result = new MySqlResultState();
            var log = new StringBuilder();
            int categoryCount = 0;
            int publisherCount = 0;

            try
            {
                using (MySqlConnection conn = new MySqlConnection(MyMySql.connStr))
                {
                    await conn.OpenAsync();

                    // ============================================
                    // 1. Populate Category Slugs
                    // ============================================
                    log.AppendLine("=== Populating Category Slugs ===");

                    string sqlCategories = "SELECT Id, Name FROM tbcategory";
                    var categoryUpdates = new List<(int id, string name, string slug)>();

                    using (var cmd = new MySqlCommand(sqlCategories, conn))
                    using (var rdr = await cmd.ExecuteReaderAsync())
                    {
                        while (await rdr.ReadAsync())
                        {
                            int id = rdr.GetInt32(0);
                            string name = rdr.GetString(1);
                            string slug = SlugHelper.GenerateCategorySlug(name);
                            categoryUpdates.Add((id, name, slug));
                        }
                    }

                    // Update category slugs
                    foreach (var (id, name, slug) in categoryUpdates)
                    {
                        string updateSql = "UPDATE tbcategory SET Slug = @slug WHERE Id = @id";
                        using (var updateCmd = new MySqlCommand(updateSql, conn))
                        {
                            updateCmd.Parameters.AddWithValue("@slug", slug);
                            updateCmd.Parameters.AddWithValue("@id", id);
                            await updateCmd.ExecuteNonQueryAsync();
                        }

                        log.AppendLine($"  [{id}] '{name}' → '{slug}'");
                        categoryCount++;
                    }

                    log.AppendLine($"\nUpdated {categoryCount} categories\n");

                    // ============================================
                    // 2. Populate Publisher Slugs
                    // ============================================
                    log.AppendLine("=== Populating Publisher Slugs ===");

                    string sqlPublishers = "SELECT Id, Name FROM tbpublisher";
                    var publisherUpdates = new List<(int id, string name, string slug)>();

                    using (var cmd = new MySqlCommand(sqlPublishers, conn))
                    using (var rdr = await cmd.ExecuteReaderAsync())
                    {
                        while (await rdr.ReadAsync())
                        {
                            int id = rdr.GetInt32(0);
                            string name = rdr.GetString(1);
                            string slug = SlugHelper.GeneratePublisherSlug(name);
                            publisherUpdates.Add((id, name, slug));
                        }
                    }

                    // Update publisher slugs
                    foreach (var (id, name, slug) in publisherUpdates)
                    {
                        string updateSql = "UPDATE tbpublisher SET Slug = @slug WHERE Id = @id";
                        using (var updateCmd = new MySqlCommand(updateSql, conn))
                        {
                            updateCmd.Parameters.AddWithValue("@slug", slug);
                            updateCmd.Parameters.AddWithValue("@id", id);
                            await updateCmd.ExecuteNonQueryAsync();
                        }

                        log.AppendLine($"  [{id}] '{name}' → '{slug}'");
                        publisherCount++;
                    }

                    log.AppendLine($"\nUpdated {publisherCount} publishers\n");
                }

                result.State = EMySqlResultState.OK;
                result.Message = $"Success! Updated {categoryCount} categories, {publisherCount} publishers";
                result.myJson = new
                {
                    categoryCount = categoryCount,
                    publisherCount = publisherCount,
                    log = log.ToString()
                };

                MyLogger.GetInstance().Info($"PopulateSlugs completed: {categoryCount} categories, {publisherCount} publishers");
            }
            catch (Exception ex)
            {
                result.State = EMySqlResultState.ERROR;
                result.Message = "Lỗi: " + ex.Message;
                MyLogger.GetInstance().Error("PopulateSlugs error: " + ex.ToString());
            }

            return JsonConvert.SerializeObject(result);
        }

        /// <summary>
        /// Convert tất cả file .jfif sang .jpg trong thư mục
        /// URL: /Dev/ConvertJfifToJpg?folderPath=xxx
        /// </summary>
        [HttpGet]
        public async Task<string> ConvertJfifToJpg(string folderPath = null)
        {
            if (await AuthentAdministratorAsync() == null)
            {
                return JsonConvert.SerializeObject(new MySqlResultState(EMySqlResultState.AUTHEN_FAIL, MySqlResultState.authenFailMessage));
            }

            MySqlResultState result = new MySqlResultState();
            int convertedCount = 0;
            int errorCount = 0;
            var log = new StringBuilder();

            try
            {
                // Default: Media/Product
                if (string.IsNullOrEmpty(folderPath))
                {
                    folderPath = Server.MapPath("~/Media/Product");
                }

                if (!Directory.Exists(folderPath))
                {
                    result.State = EMySqlResultState.ERROR;
                    result.Message = $"Thư mục không tồn tại: {folderPath}";
                    return JsonConvert.SerializeObject(result);
                }

                log.AppendLine($"=== Convert JFIF → JPG ===");
                log.AppendLine($"Thư mục: {folderPath}\n");

                // Lấy tất cả file .jfif (recursive)
                string[] jfifFiles = Directory.GetFiles(folderPath, "*.jfif", SearchOption.AllDirectories);

                log.AppendLine($"Tìm thấy {jfifFiles.Length} file JFIF\n");

                foreach (string jfifPath in jfifFiles)
                {
                    try
                    {
                        // Tạo path cho file .jpg mới
                        string jpgPath = Path.ChangeExtension(jfifPath, ".jpg");

                        // Kiểm tra file JPG đã tồn tại chưa
                        if (System.IO.File.Exists(jpgPath))
                        {
                            // JPG đã có → chỉ xóa JFIF
                            System.IO.File.Delete(jfifPath);
                            convertedCount++;
                            log.AppendLine($"⏭️  [{convertedCount}] {Path.GetFileName(jfifPath)} → (JPG đã tồn tại, chỉ xóa JFIF)");
                            MyLogger.GetInstance().Info($"Skipped (JPG exists), deleted JFIF: {jfifPath}");
                        }
                        else
                        {
                            // JPG chưa có → convert mới
                            using (MagickImage image = new MagickImage(jfifPath))
                            {
                                image.Format = MagickFormat.Jpeg;
                                image.Quality = 95; // Chất lượng 95%
                                image.Write(jpgPath);
                            }

                            // Xóa file .jfif cũ
                            System.IO.File.Delete(jfifPath);

                            convertedCount++;
                            log.AppendLine($"✅ [{convertedCount}] {Path.GetFileName(jfifPath)} → {Path.GetFileName(jpgPath)} (Converted)");
                            MyLogger.GetInstance().Info($"Converted: {jfifPath} → {jpgPath}");
                        }
                    }
                    catch (Exception ex)
                    {
                        errorCount++;
                        log.AppendLine($"❌ [Error] {Path.GetFileName(jfifPath)}: {ex.Message}");
                        MyLogger.GetInstance().Error($"Convert failed: {jfifPath}", ex);
                    }
                }

                log.AppendLine($"\n=== Kết quả ===");
                log.AppendLine($"✅ Thành công: {convertedCount} file");
                log.AppendLine($"❌ Lỗi: {errorCount} file");

                result.State = EMySqlResultState.OK;
                result.Message = $"✅ Đã convert {convertedCount} file JFIF → JPG | ❌ Lỗi: {errorCount} file";
                result.myJson = log.ToString();

                MyLogger.GetInstance().Info($"ConvertJfifToJpg completed: {convertedCount} success, {errorCount} errors");
            }
            catch (Exception ex)
            {
                result.State = EMySqlResultState.ERROR;
                result.Message = "Lỗi: " + ex.Message;
                result.myJson = log.ToString();
                MyLogger.GetInstance().Error("ConvertJfifToJpg error: " + ex.ToString());
            }

            return JsonConvert.SerializeObject(result);
        }

        /// <summary>
        /// Xem IIS logs liên quan đến file cụ thể
        /// URL: /Dev/ViewIISLogs?searchPattern=DinhTi.jpg&hours=24
        /// </summary>
        [HttpGet]
        public async Task<string> ViewIISLogs(string searchPattern = null, int hours = 24)
        {
            if (await AuthentAdministratorAsync() == null)
            {
                return JsonConvert.SerializeObject(new MySqlResultState(EMySqlResultState.AUTHEN_FAIL, MySqlResultState.authenFailMessage));
            }

            MySqlResultState result = new MySqlResultState();
            var log = new StringBuilder();

            try
            {
                // Default: tìm certificate
                if (string.IsNullOrEmpty(searchPattern))
                {
                    searchPattern = "Certificate";
                }

                // IIS log folder (default location)
                string logFolder = @"C:\inetpub\logs\LogFiles\W3SVC1";

                if (!Directory.Exists(logFolder))
                {
                    result.State = EMySqlResultState.ERROR;
                    result.Message = $"IIS log folder không tồn tại: {logFolder}";
                    return JsonConvert.SerializeObject(result);
                }

                log.AppendLine($"=== IIS Logs ===");
                log.AppendLine($"Thư mục: {logFolder}");
                log.AppendLine($"Tìm kiếm: {searchPattern}");
                log.AppendLine($"Thời gian: {hours} giờ gần đây\n");

                // Lấy các file log trong khoảng thời gian
                DateTime cutoffTime = DateTime.Now.AddHours(-hours);
                var logFiles = Directory.GetFiles(logFolder, "u_ex*.log")
                    .Where(f => System.IO.File.GetLastWriteTime(f) >= cutoffTime)
                    .OrderByDescending(f => System.IO.File.GetLastWriteTime(f))
                    .ToList();

                log.AppendLine($"Tìm thấy {logFiles.Count} file log\n");

                int matchCount = 0;
                foreach (string logFile in logFiles)
                {
                    string fileName = Path.GetFileName(logFile);
                    log.AppendLine($"--- {fileName} ---");

                    // Đọc và filter
                    string[] lines = System.IO.File.ReadAllLines(logFile);
                    var matches = lines.Where(line => !line.StartsWith("#") && line.Contains(searchPattern)).ToList();

                    if (matches.Any())
                    {
                        foreach (string match in matches)
                        {
                            matchCount++;
                            // Parse log entry
                            string[] parts = match.Split(' ');
                            if (parts.Length >= 15)
                            {
                                string date = parts[0];
                                string time = parts[1];
                                string method = parts[3];
                                string uri = parts[4];
                                string clientIP = parts[8];
                                string userAgent = parts.Length > 9 ? parts[9] : "-";
                                string statusCode = parts.Length > 11 ? parts[11] : "-";
                                string timeTaken = parts.Length > 14 ? parts[14] : "-";

                                log.AppendLine($"  [{matchCount}] {date} {time}");
                                log.AppendLine($"      {method} {uri}");
                                log.AppendLine($"      IP: {clientIP} | Status: {statusCode} | Time: {timeTaken}ms");
                                log.AppendLine($"      User-Agent: {userAgent}");
                                log.AppendLine("");
                            }
                            else
                            {
                                // Nếu parse lỗi, in raw
                                log.AppendLine($"  {match}");
                            }
                        }
                    }
                }

                log.AppendLine($"\n=== Kết quả ===");
                log.AppendLine($"Tìm thấy {matchCount} requests phù hợp");

                result.State = EMySqlResultState.OK;
                result.Message = $"Tìm thấy {matchCount} requests phù hợp với '{searchPattern}'";
                result.myJson = log.ToString();

                MyLogger.GetInstance().Info($"ViewIISLogs: {matchCount} matches for '{searchPattern}'");
            }
            catch (Exception ex)
            {
                result.State = EMySqlResultState.ERROR;
                result.Message = "Lỗi: " + ex.Message;
                result.myJson = log.ToString();
                MyLogger.GetInstance().Error("ViewIISLogs error: " + ex.ToString());
            }

            return JsonConvert.SerializeObject(result);
        }

        /// <summary>
        /// Làm mới access token của Casso
        /// </summary>
        [HttpPost]
        public async Task<string> CassoRefreshAccessToken()
        {
            if (await AuthentAdministratorAsync() == null)
            {
                return JsonConvert.SerializeObject(new MySqlResultState(EMySqlResultState.AUTHEN_FAIL, MySqlResultState.authenFailMessage));
            }

            CassoAuthen authen = await CommonCassoInvoiceAPI.GetAndSaveAccessTokenAsync(true);
            MySqlResultState result = new MySqlResultState();
            if (authen == null)
            {
                result.State = EMySqlResultState.ERROR;
                result.Message = "Làm mới thất bại";
            }

            return JsonConvert.SerializeObject(result);
        }

        /// <summary>
        /// Lấy URL ủy quyền TikTok Shop
        /// Format: https://services.tiktokshop.com/open/authorize?service_id={service_id}
        /// </summary>
        [HttpPost]
        public async Task<string> TikTokShopGenerateAuthorityUrl()
        {
            MySqlResultState result = new MySqlResultState();
            if (await AuthentAdministratorAsync() == null)
            {
                return JsonConvert.SerializeObject(new MySqlResultState(EMySqlResultState.AUTHEN_FAIL, MySqlResultState.authenFailMessage));
            }

            try
            {
                using (MySqlConnection conn = new MySqlConnection(MyMySql.connStr))
                {
                    await conn.OpenAsync();
                    var auth = await TikTokAuthMySql.GetAuthFromDBAsync(conn);

                    if (auth == null || string.IsNullOrWhiteSpace(auth.ServiceId))
                    {
                        result.State = EMySqlResultState.ERROR;
                        result.Message = "ServiceId chưa được cấu hình trong database. Vui lòng cập nhật ServiceId vào table tb_tiktok_authen trước.";
                        MyLogger.GetInstance().Error("TikTok ServiceId not found in database");
                        return JsonConvert.SerializeObject(result);
                    }

                    // TikTok Shop authorization URL
                    // Format: https://services.tiktokshop.com/open/authorize?service_id={service_id}
                    string authUrl = $"https://services.tiktokshop.com/open/authorize?service_id={auth.ServiceId}";

                    result.Message = authUrl;
                    MyLogger.GetInstance().Info($"Generated TikTok Shop auth URL with ServiceId: {auth.ServiceId}");
                }
            }
            catch (Exception ex)
            {
                Common.SetResultException(ex, result);
            }

            return JsonConvert.SerializeObject(result);
        }

        /// <summary>
        /// Lấy access token TikTok Shop từ authorization code lần đầu
        /// </summary>
        [HttpPost]
        public async Task<string> TikTokShopGetAccessTokenFromCodeForFirst(string code)
        {
            MySqlResultState result = new MySqlResultState();
            if (await AuthentAdministratorAsync() == null)
            {
                return JsonConvert.SerializeObject(new MySqlResultState(EMySqlResultState.AUTHEN_FAIL, MySqlResultState.authenFailMessage));
            }

            try
            {
                if (string.IsNullOrWhiteSpace(code))
                {
                    result.State = EMySqlResultState.ERROR;
                    result.Message = "Authorization code is required";
                    return JsonConvert.SerializeObject(result);
                }

                MyLogger.GetInstance().Info($"TikTok Shop exchanging code: {code}");

                bool isOk = await TikTokAuthAPI.TikTokAuthTokenCreateAndSaveDBAsync(code);
                if (!isOk)
                {
                    result.State = EMySqlResultState.ERROR;
                    result.Message = "Failed to exchange code for tokens. Check logs for details.";
                }
                else
                {
                    result.State = EMySqlResultState.OK;
                    result.Message = "Access token và refresh token đã được lưu thành công";
                }
            }
            catch (Exception ex)
            {
                Common.SetResultException(ex, result);
            }

            return JsonConvert.SerializeObject(result);
        }

        /// <summary>
        /// Refresh access token TikTok Shop
        /// </summary>
        [HttpPost]
        public async Task<string> TikTokShopRefreshAccessToken()
        {
            MySqlResultState result = new MySqlResultState();
            if (await AuthentAdministratorAsync() == null)
            {
                return JsonConvert.SerializeObject(new MySqlResultState(EMySqlResultState.AUTHEN_FAIL, MySqlResultState.authenFailMessage));
            }

            try
            {
                MyLogger.GetInstance().Info("TikTok Shop refreshing access token");

                bool isOk = await TikTokAuthAPI.TikTokAuthTokenRefreshAsync();
                if (!isOk)
                {
                    result.State = EMySqlResultState.ERROR;
                    result.Message = "Failed to refresh token. Check logs for details.";
                }
                else
                {
                    result.State = EMySqlResultState.OK;
                    result.Message = "Access token đã được làm mới thành công";
                }
            }
            catch (Exception ex)
            {
                Common.SetResultException(ex, result);
            }

            return JsonConvert.SerializeObject(result);
        }

        /// <summary>
        /// Get list of authorized shops from TikTok Shop
        /// API: GET /authorization/202309/shops
        /// </summary>
        [HttpPost]
        public async Task<string> TikTokShopGetAuthorizedShops()
        {
            MySqlResultState result = new MySqlResultState();
            if (await AuthentAdministratorAsync() == null)
            {
                return JsonConvert.SerializeObject(new MySqlResultState(EMySqlResultState.AUTHEN_FAIL, MySqlResultState.authenFailMessage));
            }

            try
            {
                MyLogger.GetInstance().Info("TikTok Shop getting authorized shops");

                var shopsResponse = await TikTokAuthAPI.GetAuthorizedShopsAsync();
                if (shopsResponse == null || !shopsResponse.IsSuccess())
                {
                    result.State = EMySqlResultState.ERROR;
                    result.Message = shopsResponse != null
                        ? $"TikTok API error: {shopsResponse.message}"
                        : "Failed to get authorized shops. Check logs for details.";
                }
                else if (shopsResponse.data.shops == null || shopsResponse.data.shops.Length == 0)
                {
                    result.State = EMySqlResultState.ERROR;
                    result.Message = "No authorized shops found";
                }
                else
                {
                    MyLogger.GetInstance().Info($"Retrieved {shopsResponse.data.shops.Length} authorized shop(s)");

                    // Auto-save first shop (index 0)
                    var firstShop = shopsResponse.data.shops[0];
                    bool saveOk = await TikTokAuthMySql.SaveShopInfoAsync(firstShop.id, firstShop.cipher);

                    if (!saveOk)
                    {
                        result.State = EMySqlResultState.ERROR;
                        result.Message = "Failed to save shop info. Check logs for details.";
                    }
                    else
                    {
                        result.State = EMySqlResultState.OK;
                        result.Message = $"Shop info đã được lưu thành công!\n" +
                                       $"Shop Name: {firstShop.name}\n" +
                                       $"Shop Code: {firstShop.code}\n" +
                                       $"Region: {firstShop.region}\n" +
                                       $"Seller Type: {firstShop.seller_type}\n" +
                                       $"Shop ID: {firstShop.id}\n" +
                                       $"Total Shops: {shopsResponse.data.shops.Length}";

                        MyLogger.GetInstance().Info($"Auto-saved first shop: {firstShop.name} ({firstShop.code})");
                    }
                }
            }
            catch (Exception ex)
            {
                Common.SetResultException(ex, result);
            }

            return JsonConvert.SerializeObject(result);
        }

        /// <summary>
        /// Save selected shop information (ShopId, ShopCipher) to database
        /// </summary>
        [HttpPost]
        public async Task<string> TikTokShopSaveShopInfo(string shopId = null, string shopCipher = null)
        {
            MySqlResultState result = new MySqlResultState();
            if (await AuthentAdministratorAsync() == null)
            {
                return JsonConvert.SerializeObject(new MySqlResultState(EMySqlResultState.AUTHEN_FAIL, MySqlResultState.authenFailMessage));
            }

            try
            {
                // Accept JSON body from PostJSON
                if (shopId == null || shopCipher == null)
                {
                    using (var reader = new System.IO.StreamReader(Request.InputStream))
                    {
                        string body = await reader.ReadToEndAsync();
                        var jsonData = JsonConvert.DeserializeObject<Dictionary<string, object>>(body);
                        shopId = jsonData["shopId"]?.ToString();
                        shopCipher = jsonData["shopCipher"]?.ToString();
                    }
                }

                if (string.IsNullOrWhiteSpace(shopId) || string.IsNullOrWhiteSpace(shopCipher))
                {
                    result.State = EMySqlResultState.ERROR;
                    result.Message = "ShopId và ShopCipher không được để trống";
                    return JsonConvert.SerializeObject(result);
                }

                MyLogger.GetInstance().Info($"TikTok Shop saving shop info: ShopId={shopId}, ShopCipher={shopCipher}");

                bool isOk = await TikTokAuthMySql.SaveShopInfoAsync(shopId, shopCipher);
                if (!isOk)
                {
                    result.State = EMySqlResultState.ERROR;
                    result.Message = "Failed to save shop info. Check logs for details.";
                }
                else
                {
                    result.State = EMySqlResultState.OK;
                    result.Message = "Shop information đã được lưu thành công";
                }
            }
            catch (Exception ex)
            {
                Common.SetResultException(ex, result);
            }

            return JsonConvert.SerializeObject(result);
        }

        [HttpPost]
        public async Task<string> TikTokShopTestGetOrder7Days()
        {
            MySqlResultState result = new MySqlResultState();
            if (await AuthentAdministratorAsync() == null)
            {
                return JsonConvert.SerializeObject(new MySqlResultState(EMySqlResultState.AUTHEN_FAIL, MySqlResultState.authenFailMessage));
            }

            try
            {
                MyLogger.GetInstance().Info("TikTok Shop testing get orders for last 7 days");

                // Get all orders from last 7 days
                var allOrders = await TikTokShopOrderAPI.TikTokGetAllOrdersAsync(
                    timeRange: TikTokOrderTimeRange.SevenDays,
                    orderStatus: null  // Tất cả trạng thái
                );

                if (allOrders == null)
                {
                    result.State = EMySqlResultState.ERROR;
                    result.Message = "Failed to get orders. Check logs for details.";
                    return JsonConvert.SerializeObject(result);
                }

                // Build result message
                result.State = EMySqlResultState.OK;
                result.Message = $"✅ Lấy đơn hàng 7 ngày thành công!\n\n" +
                               $"📦 Tổng số đơn hàng: {allOrders.Count}\n" +
                               $"📅 Thời gian: 7 ngày gần đây\n\n";

                if (allOrders.Count > 0)
                {
                    // Show first 5 orders as sample
                    result.Message += "🔍 Mẫu đơn hàng đầu tiên:\n";
                    int sampleCount = Math.Min(5, allOrders.Count);
                    for (int i = 0; i < sampleCount; i++)
                    {
                        var order = allOrders[i];
                        string vnStatus = TikTokOrderStatus.GetVietnameseDescription(order.status);
                        result.Message += $"\n{i + 1}. Order ID: {order.id}\n" +
                                        $"   Status: {vnStatus} ({order.status})\n" +
                                        $"   Create Time: {DateTimeOffset.FromUnixTimeSeconds(order.create_time):yyyy-MM-dd HH:mm}\n";
                    }

                    if (allOrders.Count > sampleCount)
                    {
                        result.Message += $"\n... và {allOrders.Count - sampleCount} đơn hàng khác";
                    }
                }
                else
                {
                    result.Message += "ℹ️ Không có đơn hàng nào trong 7 ngày qua.";
                }

                MyLogger.GetInstance().Info($"Successfully fetched {allOrders.Count} orders");
            }
            catch (Exception ex)
            {
                Common.SetResultException(ex, result);
            }

            return JsonConvert.SerializeObject(result);
        }
    }
}
