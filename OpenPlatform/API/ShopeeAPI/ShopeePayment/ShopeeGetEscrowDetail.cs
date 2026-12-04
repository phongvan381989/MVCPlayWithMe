using MVCPlayWithMe.General;
using MVCPlayWithMe.OpenPlatform.Model;
using MVCPlayWithMe.OpenPlatform.Model.ShopeeApp.ShopeePayment;
using Newtonsoft.Json;
using RestSharp;
using System;
using System.Collections.Generic;
using System.Net;
using System.Threading.Tasks;

namespace MVCPlayWithMe.OpenPlatform.API.ShopeeAPI.ShopeePayment
{
    public class ShopeeGetEscrowDetail
    {
        /// <summary>
        /// Lấy chi tiết kế toán của đơn hàng
        /// </summary>
        /// <returns>null nếu không lấy thành công</returns>
        public static async Task<ShopeeEscrowDetail> ShopeePaymentGetEscrowDetailAsync(string orderSN)
        {
            if (string.IsNullOrEmpty(orderSN))
                return null;

            string path = "/api/v2/payment/get_escrow_detail";

            List<DevNameValuePair> ls = new List<DevNameValuePair>();
            ls.Add(new DevNameValuePair("order_sn", orderSN));

            IRestResponse response = await CommonShopeeAPI.ShopeeGetMethodAsync(path, ls);
            if (response == null || response.StatusCode != HttpStatusCode.OK)
                return null;

            ShopeeGetEscrowDetailResponseHTTP objResponse = null;
            try
            {
                objResponse = JsonConvert.DeserializeObject<ShopeeGetEscrowDetailResponseHTTP>(response.Content, Common.jsonSerializersettings);
            }
            catch (Exception ex)
            {
                MyLogger.GetInstance().Warn(ex.Message);
                return null;
            }

            if (objResponse == null)
                return null;

            if (!string.IsNullOrEmpty(objResponse.error))
            {
                MyLogger.GetInstance().Warn($"Shopee get_escrow_detail {orderSN}: {objResponse.error} {objResponse.message}");
                return null;
            }

            return objResponse.response;
        }
    }
}
