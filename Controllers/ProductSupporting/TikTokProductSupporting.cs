using MVCPlayWithMe.General;
using MVCPlayWithMe.Models;
using MVCPlayWithMe.OpenPlatform;
using MVCPlayWithMe.OpenPlatform.API.LazadaAPI;
using MVCPlayWithMe.OpenPlatform.API.TikTokShopAPI;
using MVCPlayWithMe.OpenPlatform.Model;
using MVCPlayWithMe.OpenPlatform.Model.LazadaApp.LazadaProduct;
using MVCPlayWithMe.OpenPlatform.Model.TikTokApp;
using MVCPlayWithMe.OpenPlatform.Model.TikTokApp.TikTokProduct;
using MySqlConnector;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace MVCPlayWithMe.Controllers.ProductSupporting
{
    public class TikTokProductSupporting
    {
        static public async Task TikTokUpdatePrice(List<CommonItem> listCommonItem,
            MySqlConnection conn)
        {
            List<TikTokUpdatePriceRequest> requests = new List<TikTokUpdatePriceRequest>();

            // Lấy danh sách thuế phí
            TaxAndFee taxAndFee = await TikiDealDiscountMySql.GetTaxAndFeeAsync(Common.eTikTok, conn);

            // Lấy danh sách nhà phát hành, từ đó lấy được discount chung
            List<Publisher> listPublisher = await PublisherMySql.GetListPublisherConnectOutAsync(conn);

            // Tính giá bìa, chiết khấu hợp lý theo nhà phát hành hoặc sản phẩm, thuế, phí, lợi nhuận mong muốn.
            // Từ đó tính giá bán.
            int sale_price;

            foreach (var commonItem in listCommonItem)
            {
                var request = new TikTokUpdatePriceRequest();
                foreach (var commonModel in commonItem.models)
                {
                    if (commonModel.mapping.Count == 0)
                    {
                        continue;
                    }

                    sale_price = CommonOpenPlatform.CaculateSpecialPriceCoreFromCommonModel(commonModel,
                        listPublisher,
                        taxAndFee);

                    request.skus.Add(new TikTokUpdatePriceSku
                    {
                        id = commonModel.modelId.ToString(),
                        price = new TikTokUpdateSkuPrice
                        {
                            amount = sale_price.ToString(),
                            currency = "VND",
                            sale_price = sale_price.ToString()
                        }
                    });
                }

                await TikTokShopProductAPI.UpdatePriceAsync(commonItem.itemId.ToString(), request);
                Thread.Sleep(100);
            }

        }

        public static async Task<List<CommonItem>> TikTokUpdatePriceAll(MySqlConnection conn)
        {
            // Danh sách sản phẩm TikTok
            List<CommonItem> ls = await TikTokMySql.TikTokGetItemOnDBAsync(conn);

            await TikTokProductSupporting.TikTokUpdatePrice(ls, conn);

            return ls;
        }

        static public async Task TikTokUpdateQuantity(List<CommonItem> listCommonItem)
        {
            foreach (var commonItem in listCommonItem)
            {
                Dictionary<string, int> skuQuantities = new Dictionary<string, int>();
                foreach (var commonModel in commonItem.models)
                {
                    if (commonModel.mapping.Count == 0)
                    {
                        continue;
                    }

                    skuQuantities.Add(commonModel.modelId.ToString(), commonModel.GetQuantityFromListMapping());
                }

                TikTokUpdateInventoryResponse response = await TikTokShopProductAPI.UpdateMultipleSkuInventoriesAsync(commonItem.itemId.ToString(), skuQuantities);

                if(response.data == null &&
                    response.data.errors != null)
                {
                    foreach (var error in response.data.errors)
                    {
                        var model = commonItem.models.Find(m => m.modelId.ToString() == error.detail.sku_id);
                        if(model != null)
                        {
                            if(error.detail.extra_errors != null && error.detail.extra_errors.Count > 0)
                            {
                                model.whyUpdateFail =
                                    $" {error.message}, {error.code}, {error.detail.extra_errors[0].message}";
                            }
                            else
                            {
                                model.whyUpdateFail =
                                   $" {error.message}, {error.code}";
                            }
                        }
                    }
                }
                Thread.Sleep(100);
            }
        }

        public static async Task<List<CommonItem>> TikTokUpdateQuantityAll(MySqlConnection conn)
        {
            // Danh sách sản phẩm TikTok
            List<CommonItem> ls = await TikTokMySql.TikTokGetItemOnDBAsync(conn);

            await TikTokProductSupporting.TikTokUpdateQuantity(ls);

            return ls;
        }

        // Trả về danh sách id sản phẩm mapping với sku cập nhật lỗi
        public static async Task<List<CommonItem>> TikTokGetListNeedUpdateQuantityAndUpdateAsync(MySqlConnection conn)
        {
            List<CommonItem> listCommonItem = await TikTokMySql.TikTokGetListNeedUpdateQuantityConnectOutAsync(conn);

            await TikTokUpdateQuantity(listCommonItem);
            return listCommonItem;
        }
    }
}
