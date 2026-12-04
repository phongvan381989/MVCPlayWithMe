using MVCPlayWithMe.General;
using MVCPlayWithMe.OpenPlatform.Model;
using MVCPlayWithMe.OpenPlatform.Model.ShopeeApp.ShopeeVoucher;
using Newtonsoft.Json;
using RestSharp;
using System;
using System.Collections.Generic;
using System.Net;
using System.Threading.Tasks;

namespace MVCPlayWithMe.OpenPlatform.API.ShopeeAPI.ShopeeVoucher
{
    public class ShopeeGetVoucher
    {
        /// <summary>
        /// Lấy thông tin chi tiết voucher
        /// </summary>
        /// <returns>null nếu không lấy thành công</returns>
        public static async Task<ShopeeVoucherDetail> ShopeeVoucherGetVoucherAsync(long voucherId)
        {
            string path = "/api/v2/voucher/get_voucher";

            List<DevNameValuePair> ls = new List<DevNameValuePair>();
            ls.Add(new DevNameValuePair("voucher_id", voucherId.ToString()));

            IRestResponse response = await CommonShopeeAPI.ShopeeGetMethodAsync(path, ls);
            if (response == null)
                return null;

            ShopeeGetVoucherResponseHTTP objResponse = null;
            if (response.StatusCode == HttpStatusCode.OK)
            {
                try
                {
                    objResponse = JsonConvert.DeserializeObject<ShopeeGetVoucherResponseHTTP>(response.Content, Common.jsonSerializersettings);
                }
                catch (Exception ex)
                {
                    MyLogger.GetInstance().Warn(ex.Message);
                    return null;
                }
            }

            if (objResponse == null)
                return null;

            return objResponse.response;
        }
    }
}
