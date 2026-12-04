using MVCPlayWithMe.General;
using MVCPlayWithMe.OpenPlatform.Model;
using MVCPlayWithMe.OpenPlatform.Model.ShopeeApp.ShopeeDiscount;
using Newtonsoft.Json;
using RestSharp;
using System;
using System.Collections.Generic;
using System.Net;
using System.Threading.Tasks;

namespace MVCPlayWithMe.OpenPlatform.API.ShopeeAPI.ShopeeDiscount
{
    public class ShopeeGetDiscount
    {
        /// <summary>
        /// Lấy thông tin chi tiết chương trình giảm giá, một trang danh sách item
        /// </summary>
        /// <param name="discountId"></param>
        /// <param name="pageNo">Bắt đầu từ 1</param>
        /// <param name="pageSize"></param>
        /// <returns>null nếu không lấy thành công</returns>
        public static async Task<ShopeeDiscountDetail> ShopeeDiscountGetDiscountAsync(long discountId, int pageNo, int pageSize)
        {
            string path = "/api/v2/discount/get_discount";

            List<DevNameValuePair> ls = new List<DevNameValuePair>();
            ls.Add(new DevNameValuePair("discount_id", discountId.ToString()));
            ls.Add(new DevNameValuePair("page_no", pageNo.ToString()));
            ls.Add(new DevNameValuePair("page_size", pageSize.ToString()));

            IRestResponse response = await CommonShopeeAPI.ShopeeGetMethodAsync(path, ls);
            if (response == null || response.StatusCode != HttpStatusCode.OK)
                return null;

            ShopeeGetDiscountResponseHTTP objResponse = null;
            try
            {
                objResponse = JsonConvert.DeserializeObject<ShopeeGetDiscountResponseHTTP>(response.Content, Common.jsonSerializersettings);
            }
            catch (Exception ex)
            {
                MyLogger.GetInstance().Warn(ex.Message);
                return null;
            }

            if (objResponse == null)
                return null;

            // Khi lỗi Shopee vẫn trả "response": {}
            if (!string.IsNullOrEmpty(objResponse.error))
            {
                MyLogger.GetInstance().Warn($"Shopee get_discount {discountId}: {objResponse.error} {objResponse.message}");
                return null;
            }

            return objResponse.response;
        }

        /// <summary>
        /// Lấy thông tin chi tiết chương trình giảm giá với toàn bộ item
        /// </summary>
        /// <returns>null nếu có trang không lấy thành công</returns>
        public static async Task<ShopeeDiscountDetail> ShopeeDiscountGetDiscountAllAsync(long discountId)
        {
            const int pageSize = 50;
            int pageNo = 1;

            ShopeeDiscountDetail result = await ShopeeDiscountGetDiscountAsync(discountId, pageNo, pageSize);
            if (result == null)
                return null;

            if (result.item_list == null)
                result.item_list = new List<ShopeeDiscountItem>();

            while (result.more)
            {
                ShopeeDiscountDetail page = await ShopeeDiscountGetDiscountAsync(discountId, ++pageNo, pageSize);
                if (page == null)
                    return null;

                if (page.item_list == null || page.item_list.Count == 0)
                    break;

                result.item_list.AddRange(page.item_list);
                result.more = page.more;
            }

            return result;
        }
    }
}
