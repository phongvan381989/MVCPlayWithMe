using System.Collections.Generic;

namespace MVCPlayWithMe.OpenPlatform.Model.TikTokApp.TikTokOrder
{
    /// <summary>
    /// TikTok Shop Get Order Detail Response
    /// API: GET /order/202507/orders
    /// Returns detailed information for up to 50 orders
    /// </summary>
    public class TikTokOrderDetailResponse : TikTokCommonResponse
    {
        public TikTokOrderDetailData data { get; set; }

        public bool IsSuccess()
        {
            return code == 0;
        }
    }

    public class TikTokOrderDetailData
    {
        /// <summary>
        /// List of detailed order information (max 50 orders per request)
        /// </summary>
        public List<TikTokOrder> orders { get; set; }
    }
}
