using System.Collections.Generic;

namespace MVCPlayWithMe.OpenPlatform.Model.TikTokApp.TikTokProduct
{
    /// <summary>
    /// TikTok Shop Search Products Response
    /// API: POST /product/202502/products/search
    /// Returns a paginated list of products matching search criteria
    /// </summary>
    public class TikTokProductSearchResponse : TikTokCommonResponse
    {
        public TikTokProductSearchData data { get; set; }

        public bool IsSuccess()
        {
            return code == 0;
        }
    }

    public class TikTokProductSearchData
    {
        /// <summary>
        /// List of products matching the search criteria
        /// </summary>
        public List<TikTokProduct> products { get; set; }

        /// <summary>
        /// Total number of products matching the query
        /// </summary>
        public int total_count { get; set; }

        /// <summary>
        /// Token for retrieving the next page of results
        /// Pass this in page_token parameter for the next request
        /// </summary>
        public string next_page_token { get; set; }
    }
}
