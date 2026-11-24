using MVCPlayWithMe.OpenPlatform.Model.TikTokApp;
using RestSharp;
using System;
using System.Collections.Generic;

namespace MVCPlayWithMe.OpenPlatform.API.TikTokShopAPI
{
    /// <summary>
    /// Helper class to build TikTok Shop API requests with required headers and query parameters
    /// Handles: Content-Type, x-tts-access-token headers and app_key, timestamp, sign query params
    /// </summary>
    public static class TikTokShopRequestHelper
    {
        /// <summary>
        /// Build a complete TikTok Shop API request with all required headers and signed query parameters
        /// </summary>
        /// <param name="path">API path (e.g., "/order/202309/orders/search")</param>
        /// <param name="method">HTTP method (GET, POST, PUT, DELETE)</param>
        /// <param name="appKey">App Key from TikTok Auth</param>
        /// <param name="appSecret">App Secret for signing</param>
        /// <param name="accessToken">Access Token for authorization header</param>
        /// <param name="shopCipher">Shop Cipher (optional, can be null)</param>
        /// <param name="additionalQueryParams">Additional query parameters (optional)</param>
        /// <param name="requestBody">Request body JSON string (optional, for POST/PUT)</param>
        /// <returns>Tuple of (RestRequest, URL string)</returns>
        public static (RestRequest request, string url) BuildRequest(
            string path,
            Method method,
            string appKey,
            string appSecret,
            string accessToken,
            string shopCipher = null,
            Dictionary<string, string> additionalQueryParams = null,
            string requestBody = null)
        {
            // 1. Build query parameters with required fields
            var queryParams = new Dictionary<string, string>
            {
                { "app_key", appKey },
                { "timestamp", TikTokSigningHelper.GetTimestamp().ToString() }
            };

            // Add shop_cipher if provided
            if (!string.IsNullOrEmpty(shopCipher))
            {
                queryParams["shop_cipher"] = shopCipher;
            }

            // Add additional query parameters
            if (additionalQueryParams != null)
            {
                foreach (var param in additionalQueryParams)
                {
                    queryParams[param.Key] = param.Value;
                }
            }

            // 2. Generate signature
            string signature = TikTokSigningHelper.GenerateSignature(
                appSecret,
                path,
                queryParams,
                requestBody ?? ""
            );

            // 3. Build complete URL with all params + signature
            var urlParams = new List<string>();
            foreach (var param in queryParams)
            {
                urlParams.Add($"{param.Key}={Uri.EscapeDataString(param.Value)}");
            }
            urlParams.Add($"sign={signature}");

            string url = $"{TikTokSigningHelper.BASE_URL}{path}?{string.Join("&", urlParams)}";

            // 4. Create RestRequest with required headers
            RestRequest request = new RestRequest(url, method);
            request.AddHeader("Content-Type", "application/json");
            request.AddHeader("x-tts-access-token", accessToken);

            // 5. Add request body for POST/PUT requests
            if (!string.IsNullOrEmpty(requestBody) && (method == Method.POST || method == Method.PUT))
            {
                request.AddParameter("application/json", requestBody, ParameterType.RequestBody);
            }

            return (request, url);
        }

        /// <summary>
        /// Build request using global TikTokAuthAPI.tikTokAuth
        /// Convenience method that gets auth info from global singleton
        /// </summary>
        /// <param name="path">API path</param>
        /// <param name="method">HTTP method</param>
        /// <param name="additionalQueryParams">Additional query parameters (optional)</param>
        /// <param name="requestBody">Request body JSON string (optional)</param>
        /// <returns>Tuple of (RestRequest, URL string)</returns>
        public static (RestRequest request, string url) BuildRequest(
            string path,
            Method method,
            Dictionary<string, string> additionalQueryParams = null,
            string requestBody = null)
        {
            return BuildRequest(
                path: path,
                method: method,
                appKey: TikTokAuthAPI.tikTokAuth.AppKey,
                appSecret: TikTokAuthAPI.tikTokAuth.AppSecret,
                accessToken: TikTokAuthAPI.tikTokAuth.AccessToken,
                shopCipher: TikTokAuthAPI.tikTokAuth.ShopCipher,
                additionalQueryParams: additionalQueryParams,
                requestBody: requestBody
            );
        }
    }
}
