using MVCPlayWithMe.General;
using MVCPlayWithMe.OpenPlatform.Model.TikTokApp;
using MVCPlayWithMe.OpenPlatform.Model.TikTokApp.TikTokAuth;
using MVCPlayWithMe.OpenPlatform.Model.TikTokApp.TikTokProduct;
using Newtonsoft.Json;
using RestSharp;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace MVCPlayWithMe.OpenPlatform.API.TikTokShopAPI
{
    /// <summary>
    /// TikTok Shop Product API
    /// Handles product search, retrieval, and management operations
    /// </summary>
    public class TikTokShopProductAPI
    {
        private const string PRODUCT_SEARCH_PATH = "/product/202502/products/search";

        /// <summary>
        /// Search for products matching specified criteria (one page)
        /// API: POST /product/202502/products/search
        /// </summary>
        /// <param name="pageSize">Number of results per page (1-100, default 20)</param>
        /// <param name="pageToken">Token for next page (from previous response)</param>
        /// <param name="status">Product status filter (DRAFT, ACTIVATE, etc. - default: ALL)</param>
        /// <param name="auditStatus">Audit status filter (AUDITING, APPROVED, FAILED)</param>
        /// <param name="categoryVersion">Category tree version (v1 or v2)</param>
        /// <param name="listingPlatforms">Listing platforms filter (TIKTOK_SHOP, TOKOPEDIA)</param>
        /// <param name="listingQualityTiers">Quality tier filter (POOR, FAIR, GOOD - US only)</param>
        /// <param name="snsFilter">Subscribe and Save filter (CONFIGURED, ELIGIBLE)</param>
        /// <param name="returnDraftVersion">Return products with draft only (true/false)</param>
        /// <param name="sellerSkus">Filter by seller SKU codes</param>
        /// <param name="skuIds">Filter by SKU IDs (max 10)</param>
        /// <param name="createTimeGe">Filter products created on or after this time (Unix timestamp)</param>
        /// <param name="createTimeLe">Filter products created on or before this time (Unix timestamp)</param>
        /// <param name="updateTimeGe">Filter products updated on or after this time (Unix timestamp)</param>
        /// <param name="updateTimeLe">Filter products updated on or before this time (Unix timestamp)</param>
        /// <returns>Product search response with paginated results</returns>
        public static async Task<TikTokProductSearchResponse> SearchProductsAsync_OnePage(
            int pageSize = 20,
            string pageToken = null,
            string status = null,
            string[] auditStatus = null,
            string categoryVersion = null,
            string[] listingPlatforms = null,
            string[] listingQualityTiers = null,
            string snsFilter = null,
            bool? returnDraftVersion = null,
            string[] sellerSkus = null,
            string[] skuIds = null,
            long? createTimeGe = null,
            long? createTimeLe = null,
            long? updateTimeGe = null,
            long? updateTimeLe = null)
        {
            try
            {
                // Check and refresh token if needed
                bool isTokenValid = await TikTokAuthAPI.CheckAndRefreshTokenIfNeededAsync();
                if (!isTokenValid)
                {
                    MyLogger.GetInstance().Error("TikTok auth not found or refresh failed");
                    return null;
                }

                // Build request body with filters
                var requestBody = new Dictionary<string, object>();

                // Status filters
                if (!string.IsNullOrEmpty(status))
                    requestBody["status"] = status;

                if (auditStatus != null && auditStatus.Length > 0)
                    requestBody["audit_status"] = auditStatus;

                // Category and platform filters
                if (!string.IsNullOrEmpty(categoryVersion))
                    requestBody["category_version"] = categoryVersion;

                if (listingPlatforms != null && listingPlatforms.Length > 0)
                    requestBody["listing_platforms"] = listingPlatforms;

                if (listingQualityTiers != null && listingQualityTiers.Length > 0)
                    requestBody["listing_quality_tiers"] = listingQualityTiers;

                // SNS and draft filters
                if (!string.IsNullOrEmpty(snsFilter))
                    requestBody["sns_filter"] = snsFilter;

                if (returnDraftVersion.HasValue)
                    requestBody["return_draft_version"] = returnDraftVersion.Value;

                // SKU filters
                if (sellerSkus != null && sellerSkus.Length > 0)
                    requestBody["seller_skus"] = sellerSkus;

                if (skuIds != null && skuIds.Length > 0)
                {
                    if (skuIds.Length > 10)
                    {
                        MyLogger.GetInstance().Warn($"sku_ids exceeded max count of 10, only using first 10");
                        Array.Resize(ref skuIds, 10);
                    }
                    requestBody["sku_ids"] = skuIds;
                }

                // Time filters
                if (createTimeGe.HasValue)
                    requestBody["create_time_ge"] = createTimeGe.Value;

                if (createTimeLe.HasValue)
                    requestBody["create_time_le"] = createTimeLe.Value;

                if (updateTimeGe.HasValue)
                    requestBody["update_time_ge"] = updateTimeGe.Value;

                if (updateTimeLe.HasValue)
                    requestBody["update_time_le"] = updateTimeLe.Value;

                string requestBodyJson = JsonConvert.SerializeObject(requestBody);

                // Query parameters (page_size, page_token)
                var queryParams = new Dictionary<string, string>
                {
                    { "page_size", pageSize.ToString() }
                };

                if (!string.IsNullOrEmpty(pageToken))
                    queryParams["page_token"] = pageToken;

                // Build request with helper (auto-adds: Content-Type, x-tts-access-token, app_key, timestamp, shop_cipher, sign)
                var (request, url) = TikTokShopRequestHelper.BuildRequest(
                    path: PRODUCT_SEARCH_PATH,
                    method: Method.POST,
                    additionalQueryParams: queryParams,
                    requestBody: requestBodyJson
                );

                IRestResponse response = Common.client.Execute(request);
                MyLogger.InfoRestLog(Common.client, request, response);

                if (!response.IsSuccessful)
                {
                    MyLogger.GetInstance().Error($"TikTok SearchProducts failed: {response.StatusCode} - {response.Content}");
                    return null;
                }

                // Parse response
                TikTokProductSearchResponse searchResponse =
                    JsonConvert.DeserializeObject<TikTokProductSearchResponse>(response.Content,
                    Common.jsonSerializersettings);

                return searchResponse;
            }
            catch (Exception ex)
            {
                MyLogger.GetInstance().Error($"TikTok SearchProducts exception: {ex}");
                return null;
            }
        }

        /// <summary>
        /// Search for ALL products matching criteria (auto-pagination)
        /// Fetches all pages automatically until no more results
        /// </summary>
        /// <param name="status">Product status filter (default: ALL)</param>
        /// <param name="auditStatus">Audit status filter</param>
        /// <param name="createTimeGe">Filter products created on or after this time (Unix timestamp)</param>
        /// <param name="createTimeLe">Filter products created on or before this time (Unix timestamp)</param>
        /// <param name="maxPages">Maximum pages to fetch (default 100, safety limit)</param>
        /// <returns>List of all products matching criteria</returns>
        public static async Task<List<TikTokProduct>> SearchAllProductsAsync(
            string status = null,
            string[] auditStatus = null,
            long? createTimeGe = null,
            long? createTimeLe = null,
            int maxPages = 100)
        {
            try
            {
                MyLogger.GetInstance().Info($"TikTok SearchAllProducts - Status: {status ?? "ALL"}, AuditStatus: {(auditStatus != null ? string.Join(",", auditStatus) : "ALL")}");

                // Collect all products from all pages
                var allProducts = new List<TikTokProduct>();
                string pageToken = null;
                int pageCount = 0;
                int? totalCount = null;

                do
                {
                    pageCount++;
                    MyLogger.GetInstance().Info($"Fetching page {pageCount}, pageToken: {pageToken ?? "null"}");

                    var response = await SearchProductsAsync_OnePage(
                        pageSize: 100,
                        pageToken: pageToken,
                        status: status,
                        auditStatus: auditStatus,
                        createTimeGe: createTimeGe,
                        createTimeLe: createTimeLe
                    );

                    if (response == null || !response.IsSuccess())
                    {
                        MyLogger.GetInstance().Error($"Failed to get products on page {pageCount}: {response?.message}");
                        break;
                    }

                    // Store total_count from first response
                    if (!totalCount.HasValue && response.data?.total_count > 0)
                    {
                        totalCount = response.data.total_count;
                        MyLogger.GetInstance().Info($"Total products to fetch: {totalCount.Value}");
                    }

                    // Add products from this page
                    if (response.data?.products != null && response.data.products.Count > 0)
                    {
                        allProducts.AddRange(response.data.products);
                        MyLogger.GetInstance().Info($"Page {pageCount}: Got {response.data.products.Count} products, total so far: {allProducts.Count}");
                    }
                    else
                    {
                        MyLogger.GetInstance().Info($"Page {pageCount}: No products returned");
                        break; // No more products, exit loop
                    }

                    // Check if we have collected all products based on total_count
                    if (totalCount.HasValue && allProducts.Count >= totalCount.Value)
                    {
                        MyLogger.GetInstance().Info($"Collected all products ({allProducts.Count}/{totalCount.Value}), stopping pagination");
                        break;
                    }

                    // Get next page token
                    pageToken = response.data?.next_page_token;

                    // Safety check to prevent infinite loop
                    if (pageCount >= maxPages)
                    {
                        MyLogger.GetInstance().Warn($"Reached max page limit ({maxPages}), stopping pagination");
                        break;
                    }

                } while (!string.IsNullOrEmpty(pageToken));

                MyLogger.GetInstance().Info($"Successfully fetched {allProducts.Count} products in {pageCount} page(s)");
                return allProducts;
            }
            catch (Exception ex)
            {
                MyLogger.GetInstance().Error($"TikTok SearchAllProducts exception: {ex}");
                return new List<TikTokProduct>();
            }
        }

        /// <summary>
        /// Search products by seller SKU codes
        /// Convenience method for searching specific products by their internal SKU codes
        /// </summary>
        /// <param name="sellerSkus">Array of seller SKU codes to search for</param>
        /// <returns>Product search response</returns>
        public static async Task<TikTokProductSearchResponse> SearchProductsBySellerSkuAsync(params string[] sellerSkus)
        {
            if (sellerSkus == null || sellerSkus.Length == 0)
            {
                MyLogger.GetInstance().Error("Seller SKUs are required");
                return null;
            }

            return await SearchProductsAsync_OnePage(
                pageSize: 100,
                sellerSkus: sellerSkus
            );
        }

        /// <summary>
        /// Search products by SKU IDs
        /// Convenience method for searching specific products by TikTok Shop SKU IDs
        /// </summary>
        /// <param name="skuIds">Array of SKU IDs (max 10)</param>
        /// <returns>Product search response</returns>
        public static async Task<TikTokProductSearchResponse> SearchProductsBySkuIdAsync(params string[] skuIds)
        {
            if (skuIds == null || skuIds.Length == 0)
            {
                MyLogger.GetInstance().Error("SKU IDs are required");
                return null;
            }

            if (skuIds.Length > 10)
            {
                MyLogger.GetInstance().Error($"Maximum 10 SKU IDs allowed, got {skuIds.Length}");
                return null;
            }

            return await SearchProductsAsync_OnePage(
                pageSize: 100,
                skuIds: skuIds
            );
        }

        /// <summary>
        /// Get ALL products created within the specified time range (auto-pagination)
        /// Lấy TẤT CẢ sản phẩm được tạo trong khoảng thời gian x ngày gần đây
        /// </summary>
        /// <param name="timeRange">Time range: 1 day, 7 days, or 30 days</param>
        /// <param name="status">
        /// Product status filter:
        /// - null or empty = Tất Cả (All)
        /// - TikTokProductStatus.ACTIVATE = Đang Hoạt Động
        /// - TikTokProductStatus.DRAFT = Nháp
        /// - TikTokProductStatus.PENDING = Chờ Duyệt
        /// </param>
        /// <param name="auditStatus">Audit status filter (AUDITING, APPROVED, FAILED)</param>
        /// <param name="maxPages">Maximum pages to fetch (default 100, safety limit)</param>
        /// <returns>List of all products created within the time range</returns>
        public static async Task<List<TikTokProduct>> GetProductsByCreateTimeAsync(
            TikTokProductTimeRange timeRange = TikTokProductTimeRange.SevenDays,
            string status = null,
            string[] auditStatus = null,
            int maxPages = 100)
        {
            MyLogger.GetInstance().Info($"TikTok GetProductsByCreateTime - TimeRange: {timeRange} days, Status: {status ?? "ALL"}");

            // Calculate time range
            long now = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
            long startTime = now - ((int)timeRange * 24 * 60 * 60); // Convert days to seconds

            MyLogger.GetInstance().Info($"Fetching products created from {DateTimeOffset.FromUnixTimeSeconds(startTime):yyyy-MM-dd HH:mm} to {DateTimeOffset.FromUnixTimeSeconds(now):yyyy-MM-dd HH:mm}");

            // Call SearchAllProductsAsync with time filters
            return await SearchAllProductsAsync(
                status: status,
                auditStatus: auditStatus,
                createTimeGe: startTime,
                createTimeLe: now,
                maxPages: maxPages
            );
        }

        /// <summary>
        /// Get ALL products created within custom number of days (auto-pagination)
        /// Lấy TẤT CẢ sản phẩm được tạo trong x ngày gần đây (số ngày tùy chỉnh)
        /// </summary>
        /// <param name="daysBack">Number of days to look back (e.g., 1, 7, 30, 90)</param>
        /// <param name="status">Product status filter (null = all)</param>
        /// <param name="auditStatus">Audit status filter</param>
        /// <param name="maxPages">Maximum pages to fetch (default 100)</param>
        /// <returns>List of all products created within the specified days</returns>
        public static async Task<List<TikTokProduct>> GetProductsByCreateTimeAsync(
            int daysBack,
            string status = null,
            string[] auditStatus = null,
            int maxPages = 100)
        {
            // Convert days to enum for logging consistency
            TikTokProductTimeRange timeRange;
            switch (daysBack)
            {
                case 1:
                    timeRange = TikTokProductTimeRange.OneDay;
                    break;
                case 7:
                    timeRange = TikTokProductTimeRange.SevenDays;
                    break;
                case 30:
                    timeRange = TikTokProductTimeRange.ThirtyDays;
                    break;
                default:
                    timeRange = TikTokProductTimeRange.ThirtyDays;
                    break;
            }

            return await GetProductsByCreateTimeAsync(timeRange, status, auditStatus, maxPages);
        }

        /// <summary>
        /// Get complete product information by product ID
        /// API: GET /product/202309/products/{product_id}
        /// Returns all product properties including description, images, attributes, etc.
        /// </summary>
        /// <param name="productId">TikTok Shop product ID</param>
        /// <param name="returnDraftVersion">
        /// True: Return draft version if exists
        /// False: Return latest/live version
        /// Default: False
        /// </param>
        /// <param name="returnUnderReviewVersion">
        /// True: Return version currently under review (if exists)
        /// False: Return live version
        /// Default: False
        /// Note: Mutually exclusive with returnDraftVersion
        /// </param>
        /// <param name="locale">Language/locale for response (e.g., "en", "vi")</param>
        /// <param name="queryOptions">
        /// Options for retrieving additional product information
        /// Default: ["GET_PRODUCT_DETAIL_URL"] - automatically retrieves product detail URL
        /// Pass empty array new string[0] to disable all options
        /// Currently supported:
        /// - TikTokProductQueryOptions.GET_PRODUCT_DETAIL_URL: Returns product detail URL with deep link to TikTok app
        /// </param>
        /// <returns>Product detail object with complete information, or null if failed</returns>
        public static async Task<TikTokProductDetail> GetProductDetailAsync(
            string productId,
            bool returnDraftVersion = false,
            bool returnUnderReviewVersion = false,
            string locale = null,
            string[] queryOptions = null)
        {
            try
            {
                if (string.IsNullOrEmpty(productId))
                {
                    MyLogger.GetInstance().Error("Product ID is required");
                    return null;
                }

                // Check and refresh token if needed
                bool isTokenValid = await TikTokAuthAPI.CheckAndRefreshTokenIfNeededAsync();
                if (!isTokenValid)
                {
                    MyLogger.GetInstance().Error("TikTok auth not found or refresh failed");
                    return null;
                }

                // Validate mutually exclusive parameters
                if (returnDraftVersion && returnUnderReviewVersion)
                {
                    MyLogger.GetInstance().Warn("returnDraftVersion and returnUnderReviewVersion are mutually exclusive, using returnDraftVersion");
                    returnUnderReviewVersion = false;
                }

                // Set default query_options if not specified
                if (queryOptions == null)
                {
                    queryOptions = new[] { TikTokProductQueryOptions.GET_PRODUCT_DETAIL_URL };
                }

                const string PRODUCT_DETAIL_PATH = "/product/202309/products/{product_id}";

                // Build path with product_id
                string path = PRODUCT_DETAIL_PATH.Replace("{product_id}", productId);

                // Build query parameters
                var queryParams = new Dictionary<string, string>();

                if (returnDraftVersion)
                    queryParams["return_draft_version"] = "true";

                if (returnUnderReviewVersion)
                    queryParams["return_under_review_version"] = "true";

                if (!string.IsNullOrEmpty(locale))
                    queryParams["locale"] = locale;

                // Add query_options as comma-separated string
                if (queryOptions.Length > 0)
                {
                    queryParams["query_options"] = string.Join(",", queryOptions);
                    MyLogger.GetInstance().Info($"Query options: {queryParams["query_options"]}");
                }

                // Build request with helper (auto-adds: Content-Type, x-tts-access-token, app_key, timestamp, shop_cipher, sign)
                var (request, url) = TikTokShopRequestHelper.BuildRequest(
                    path: path,
                    method: Method.GET,
                    additionalQueryParams: queryParams,
                    requestBody: null
                );

                IRestResponse response = Common.client.Execute(request);
                MyLogger.InfoRestLog(Common.client, request, response);

                if (!response.IsSuccessful)
                {
                    MyLogger.GetInstance().Error($"TikTok GetProduct failed: {response.StatusCode} - {response.Content}");
                    return null;
                }

                // Parse response
                JsonSerializerSettings settings = new JsonSerializerSettings
                {
                    NullValueHandling = NullValueHandling.Ignore,
                    MissingMemberHandling = MissingMemberHandling.Ignore
                };

                TikTokProductDetailResponse productDetailResponse =
                    JsonConvert.DeserializeObject<TikTokProductDetailResponse>(response.Content, settings);

                if (productDetailResponse == null || !productDetailResponse.IsSuccess())
                {
                    MyLogger.GetInstance().Error($"TikTok GetProduct failed: {productDetailResponse?.message ?? "null response"}");
                    return null;
                }

                return productDetailResponse.data;
            }
            catch (Exception ex)
            {
                MyLogger.GetInstance().Error($"TikTok GetProduct exception: {ex}");
                return null;
            }
        }

        /// <summary>
        /// Get product information (basic overload)
        /// Returns live version with product detail URL (deep link)
        /// </summary>
        /// <param name="productId">TikTok Shop product ID</param>
        /// <returns>Product detail object with product_detail_url included by default, or null if failed</returns>
        public static async Task<TikTokProductDetail> GetProductDetailAsync(string productId)
        {
            // Default: Include GET_PRODUCT_DETAIL_URL
            return await GetProductDetailAsync(
                productId: productId,
                returnDraftVersion: false,
                returnUnderReviewVersion: false,
                locale: null,
                queryOptions: new[] { TikTokProductQueryOptions.GET_PRODUCT_DETAIL_URL }
            );
        }

        /// <summary>
        /// Get multiple products by their IDs
        /// Convenience method to fetch several products at once
        /// </summary>
        /// <param name="productIds">Array of product IDs to fetch</param>
        /// <returns>Dictionary mapping product ID to product detail object</returns>
        public static async Task<Dictionary<string, TikTokProductDetail>> GetProductsDetailAsync(params string[] productIds)
        {
            var results = new Dictionary<string, TikTokProductDetail>();

            if (productIds == null || productIds.Length == 0)
            {
                MyLogger.GetInstance().Error("Product IDs are required");
                return results;
            }

            MyLogger.GetInstance().Info($"Fetching {productIds.Length} products");

            foreach (var productId in productIds)
            {
                var product = await GetProductDetailAsync(productId);
                if (product != null)
                {
                    results[productId] = product;
                }
            }

            MyLogger.GetInstance().Info($"Successfully fetched {results.Count}/{productIds.Length} products");
            return results;
        }

        /// <summary>
        /// Get detailed product information for all products created within the specified time range
        /// Lấy TOÀN BỘ THÔNG TIN CHI TIẾT của sản phẩm được tạo trong x ngày gần đây
        /// Step 1: Search products by create time (get basic list)
        /// Step 2: Get full detail for each product (with description, images, attributes, etc.)
        /// </summary>
        /// <param name="timeRange">Time range: 1 day, 7 days, or 30 days</param>
        /// <param name="status">
        /// Product status filter:
        /// - null or empty = Tất Cả (All)
        /// - TikTokProductStatus.ACTIVATE = Đang Hoạt Động
        /// - TikTokProductStatus.DRAFT = Nháp
        /// </param>
        /// <param name="auditStatus">Audit status filter (AUDITING, APPROVED, FAILED)</param>
        /// <param name="maxPages">Maximum pages to fetch in search step (default 100)</param>
        /// <returns>List of detailed product information</returns>
        public static async Task<List<TikTokProductDetail>> GetProductDetailsByCreateTimeAsync(
            TikTokProductTimeRange timeRange = TikTokProductTimeRange.SevenDays,
            string status = null,
            string[] auditStatus = null,
            int maxPages = 100)
        {
            try
            {
                MyLogger.GetInstance().Info($"TikTok GetProductDetailsByCreateTime - TimeRange: {timeRange} days, Status: {status ?? "ALL"}");

                // Step 1: Search to get basic product list
                var basicProducts = await GetProductsByCreateTimeAsync(timeRange, status, auditStatus, maxPages);

                if (basicProducts == null || basicProducts.Count == 0)
                {
                    MyLogger.GetInstance().Info("No products found in search step");
                    return new List<TikTokProductDetail>();
                }

                MyLogger.GetInstance().Info($"Found {basicProducts.Count} products, fetching details...");

                // Step 2: Get full details for each product
                return await GetProductDetailsFromProductsAsync(basicProducts);
            }
            catch (Exception ex)
            {
                MyLogger.GetInstance().Error($"TikTok GetProductDetailsByCreateTime exception: {ex}");
                return new List<TikTokProductDetail>();
            }
        }

        /// <summary>
        /// Get detailed product information for all products created within custom number of days
        /// Lấy TOÀN BỘ THÔNG TIN CHI TIẾT của sản phẩm được tạo trong x ngày tùy chỉnh
        /// </summary>
        /// <param name="daysBack">Number of days to look back (e.g., 1, 7, 30, 90)</param>
        /// <param name="status">Product status filter (null = all)</param>
        /// <param name="auditStatus">Audit status filter</param>
        /// <param name="maxPages">Maximum pages to fetch in search step (default 100)</param>
        /// <returns>List of detailed product information</returns>
        public static async Task<List<TikTokProductDetail>> GetProductDetailsByCreateTimeAsync(
            int daysBack,
            string status = null,
            string[] auditStatus = null,
            int maxPages = 100)
        {
            // Convert days to enum for logging consistency
            TikTokProductTimeRange timeRange;
            switch (daysBack)
            {
                case 1:
                    timeRange = TikTokProductTimeRange.OneDay;
                    break;
                case 7:
                    timeRange = TikTokProductTimeRange.SevenDays;
                    break;
                case 30:
                    timeRange = TikTokProductTimeRange.ThirtyDays;
                    break;
                default:
                    timeRange = TikTokProductTimeRange.ThirtyDays;
                    break;
            }

            return await GetProductDetailsByCreateTimeAsync(timeRange, status, auditStatus, maxPages);
        }

        public static async Task<List<TikTokProductDetail>> GetProductDetailsFromProductsAsync(List<TikTokProduct> basicProducts)
        {
            if (basicProducts == null || basicProducts.Count == 0)
            {
                MyLogger.GetInstance().Info("No products found in search step");
                return new List<TikTokProductDetail>();
            }

            MyLogger.GetInstance().Info($"Found {basicProducts.Count} products, fetching details...");

            // Step 2: Get full details for each product
            var detailedProducts = new List<TikTokProductDetail>();
            int successCount = 0;
            int failCount = 0;

            foreach (var basicProduct in basicProducts)
            {
                try
                {
                    var productDetail = await GetProductDetailAsync(basicProduct.id);
                    if (productDetail != null)
                    {
                        detailedProducts.Add(productDetail);
                        successCount++;
                    }
                    else
                    {
                        failCount++;
                        MyLogger.GetInstance().Warn($"Failed to get detail for product ID: {basicProduct.id}");
                    }
                }
                catch (Exception ex)
                {
                    failCount++;
                    MyLogger.GetInstance().Error($"Exception getting detail for product ID {basicProduct.id}: {ex}");
                }

                Thread.Sleep(100); // Sleep 100ms between requests to avoid rate limits
            }

            MyLogger.GetInstance().Info($"Successfully fetched details: {successCount}/{basicProducts.Count} products (Failed: {failCount})");
            return detailedProducts;
        }

        // Lấy danh sách chi tiết tất cả sản phẩm, sẽ khá nặng nên hạn chế sử dụng
        public static async Task<List<TikTokProductDetail>> GetProductDetailsAllAsync()
        {
            //// Temporary test
            //var response = await SearchProductsAsync_OnePage(
            //            pageSize: 100,
            //            pageToken: null,
            //            status: null,
            //            auditStatus: null,
            //            createTimeGe: null,
            //            createTimeLe: null
            //        );
            //var basicProducts = response.data.products;
            var basicProducts = await SearchAllProductsAsync();
            return await GetProductDetailsFromProductsAsync(basicProducts);
        }

        /// <summary>
        /// Update the price of multiple SKUs belonging to a product
        /// API: POST /product/202309/products/{product_id}/prices/update
        ///
        /// Requirements:
        /// - Product must be in ACTIVATE status
        /// - Product must NOT be included in any ongoing promotions
        /// - All SKU IDs must belong to the same product
        /// </summary>
        /// <param name="productId">TikTok Shop product ID</param>
        /// <param name="request">Update price request containing SKU price information</param>
        /// <returns>Update price response (data field is always empty on success)</returns>
        public static async Task<TikTokUpdatePriceResponse> UpdatePriceAsync(
            string productId,
            TikTokUpdatePriceRequest request)
        {
            try
            {
                // Validate inputs
                if (string.IsNullOrEmpty(productId))
                {
                    MyLogger.GetInstance().Error("Product ID is required");
                    return null;
                }

                if (request == null || request.skus == null || request.skus.Count == 0)
                {
                    MyLogger.GetInstance().Error("Request must contain at least one SKU");
                    return null;
                }

                MyLogger.GetInstance().Info($"TikTok UpdatePrice - ProductID: {productId}, SKU count: {request.skus.Count}");

                // Check and refresh token if needed
                bool isTokenValid = await TikTokAuthAPI.CheckAndRefreshTokenIfNeededAsync();
                if (!isTokenValid)
                {
                    MyLogger.GetInstance().Error("TikTok auth not found or refresh failed");
                    return null;
                }

                // Build API path
                string path = $"/product/202309/products/{productId}/prices/update";
                string requestBody = JsonConvert.SerializeObject(request, Common.jsonSerializersettings);
                // Build request with helper (auto-adds: Content-Type, x-tts-access-token, app_key, timestamp, shop_cipher, sign)
                var (restRequest, url) = TikTokShopRequestHelper.BuildRequest(
                    path: path,
                    method: Method.POST,
                    additionalQueryParams: null,
                    requestBody: requestBody
                );

                // Execute request
                IRestResponse response = Common.client.Execute(restRequest);
                MyLogger.InfoRestLog(Common.client, restRequest, response);

                if (!response.IsSuccessful)
                {
                    MyLogger.GetInstance().Error($"TikTok UpdatePrice failed: {response.StatusCode} - {response.Content}");
                    return null;
                }

                // Parse response
                JsonSerializerSettings settings = new JsonSerializerSettings
                {
                    NullValueHandling = NullValueHandling.Ignore,
                    MissingMemberHandling = MissingMemberHandling.Ignore
                };

                TikTokUpdatePriceResponse updatePriceResponse =
                    JsonConvert.DeserializeObject<TikTokUpdatePriceResponse>(response.Content, settings);

                if (updatePriceResponse == null || !updatePriceResponse.IsSuccess())
                {
                    MyLogger.GetInstance().Error($"TikTok UpdatePrice failed: {updatePriceResponse?.message ?? "null response"}");
                    return updatePriceResponse; // Return response even if failed, so caller can see error message
                }

                MyLogger.GetInstance().Info($"TikTok UpdatePrice successful - ProductID: {productId}");
                return updatePriceResponse;
            }
            catch (Exception ex)
            {
                MyLogger.GetInstance().Error($"TikTok UpdatePrice exception: {ex}");
                return null;
            }
        }

        /// <summary>
        /// Update price for a single SKU
        /// Convenience method for updating one SKU's price
        /// </summary>
        /// <param name="productId">TikTok Shop product ID</param>
        /// <param name="skuId">SKU ID to update</param>
        /// <param name="amount">New price amount (string format, e.g., "19.99")</param>
        /// <param name="currency">Currency code (USD, VND, etc.)</param>
        /// <param name="salePrice">Sale price for global sellers (optional, required for JP/US using China warehouses)</param>
        /// <returns>Update price response</returns>
        public static async Task<TikTokUpdatePriceResponse> UpdateSkuPriceAsync(
            string productId,
            string skuId,
            string amount,
            string currency = "VND",
            string salePrice = null)
        {
            var request = new TikTokUpdatePriceRequest
            {
                skus = new List<TikTokUpdatePriceSku>
                {
                    new TikTokUpdatePriceSku
                    {
                        id = skuId,
                        price = new TikTokUpdateSkuPrice
                        {
                            amount = amount,
                            currency = currency,
                            sale_price = salePrice
                        }
                    }
                }
            };

            return await UpdatePriceAsync(productId, request);
        }

        /// <summary>
        /// Update prices for multiple SKUs of the same product
        /// Convenience method for batch price updates
        /// </summary>
        /// <param name="productId">TikTok Shop product ID</param>
        /// <param name="skuPrices">Dictionary mapping SKU ID to (amount, currency, salePrice)</param>
        /// <returns>Update price response</returns>
        public static async Task<TikTokUpdatePriceResponse> UpdateMultipleSkuPricesAsync(
            string productId,
            Dictionary<string, (string amount, string currency, string salePrice)> skuPrices)
        {
            if (skuPrices == null || skuPrices.Count == 0)
            {
                MyLogger.GetInstance().Error("SKU prices dictionary is required");
                return null;
            }

            var request = new TikTokUpdatePriceRequest();

            foreach (var kvp in skuPrices)
            {
                request.skus.Add(new TikTokUpdatePriceSku
                {
                    id = kvp.Key,
                    price = new TikTokUpdateSkuPrice
                    {
                        amount = kvp.Value.amount,
                        currency = kvp.Value.currency,
                        sale_price = kvp.Value.salePrice
                    }
                });
            }

            return await UpdatePriceAsync(productId, request);
        }

        #region Update Inventory

        /// <summary>
        /// Update the inventory quantity of SKUs belonging to a product
        /// API: POST /product/202309/products/{product_id}/inventory/update
        ///
        /// Requirements:
        /// - Product must NOT be in FREEZE or DELETED status
        /// - Must include ALL warehouse IDs assigned to each SKU
        /// - All SKU IDs must belong to the same product
        /// </summary>
        /// <param name="productId">TikTok Shop product ID</param>
        /// <param name="request">Update inventory request containing SKU inventory information</param>
        /// <returns>Update inventory response with error details if any</returns>
        public static async Task<TikTokUpdateInventoryResponse> UpdateInventoryAsync(
            string productId,
            TikTokUpdateInventoryRequest request)
        {
            try
            {
                // Validate inputs
                if (string.IsNullOrEmpty(productId))
                {
                    MyLogger.GetInstance().Error("Product ID is required");
                    return null;
                }

                if (request == null || request.skus == null || request.skus.Count == 0)
                {
                    MyLogger.GetInstance().Error("Request must contain at least one SKU");
                    return null;
                }

                MyLogger.GetInstance().Info($"TikTok UpdateInventory - ProductID: {productId}, SKU count: {request.skus.Count}");

                // Check and refresh token if needed
                bool isTokenValid = await TikTokAuthAPI.CheckAndRefreshTokenIfNeededAsync();
                if (!isTokenValid)
                {
                    MyLogger.GetInstance().Error("TikTok auth not found or refresh failed");
                    return null;
                }

                // Build API path
                string path = $"/product/202309/products/{productId}/inventory/update";

                string requestBody = JsonConvert.SerializeObject(request, Common.jsonSerializersettings);
                // Build request with helper (auto-adds: Content-Type, x-tts-access-token, app_key, timestamp, shop_cipher, sign)
                var (restRequest, url) = TikTokShopRequestHelper.BuildRequest(
                    path: path,
                    method: Method.POST,
                    additionalQueryParams: null,
                    requestBody: requestBody
                );

                // Execute request
                IRestResponse response = Common.client.Execute(restRequest);
                MyLogger.InfoRestLog(Common.client, restRequest, response);

                if (!response.IsSuccessful)
                {
                    MyLogger.GetInstance().Error($"TikTok UpdateInventory failed: {response.StatusCode} - {response.Content}");
                    return null;
                }

                // Parse response
                TikTokUpdateInventoryResponse updateInventoryResponse =
                    JsonConvert.DeserializeObject<TikTokUpdateInventoryResponse>(response.Content, Common.jsonSerializersettings);

                if (updateInventoryResponse == null)
                {
                    MyLogger.GetInstance().Error("TikTok UpdateInventory failed: null response");
                    return null;
                }

                if (!updateInventoryResponse.IsSuccess())
                {
                    MyLogger.GetInstance().Error($"TikTok UpdateInventory failed: {updateInventoryResponse.message}");

                    // Log detailed error information
                    if (updateInventoryResponse.HasErrors())
                    {
                        foreach (var error in updateInventoryResponse.data.errors)
                        {
                            MyLogger.GetInstance().Error($"  Error {error.code}: {error.message}");
                            if (error.detail != null)
                            {
                                MyLogger.GetInstance().Error($"    SKU ID: {error.detail.sku_id}");
                                if (error.detail.extra_errors != null)
                                {
                                    foreach (var extraError in error.detail.extra_errors)
                                    {
                                        MyLogger.GetInstance().Error($"      Warehouse {extraError.warehouse_id}: {extraError.code} - {extraError.message}");
                                    }
                                }
                            }
                        }
                    }

                    return updateInventoryResponse; // Return response even if failed, so caller can see error details
                }

                MyLogger.GetInstance().Info($"TikTok UpdateInventory successful - ProductID: {productId}");
                return updateInventoryResponse;
            }
            catch (Exception ex)
            {
                MyLogger.GetInstance().Error($"TikTok UpdateInventory exception: {ex}");
                return null;
            }
        }

        /// <summary>
        /// Update inventory for a single SKU (simple overload)
        /// Only updates quantity, ignores backorder and handling time
        /// Use this for basic inventory sync - just update stock quantity
        /// </summary>
        /// <param name="productId">TikTok Shop product ID</param>
        /// <param name="skuId">SKU ID to update</param>
        /// <param name="quantity">In-stock quantity (1-99999)</param>
        /// <returns>Update inventory response</returns>
        public static async Task<TikTokUpdateInventoryResponse> UpdateSkuInventoryAsync(
            string productId,
            string skuId,
            int quantity)
        {
            return await UpdateSkuInventoryAsync(productId, skuId, quantity, null, null, null);
        }

        /// <summary>
        /// Update inventory for a single SKU with one warehouse (full version)
        /// Convenience method for inventory updates with backorder and handling time
        /// </summary>
        /// <param name="productId">TikTok Shop product ID</param>
        /// <param name="skuId">SKU ID to update</param>
        /// <param name="quantity">In-stock quantity (1-99999)</param>
        /// <param name="warehouseId">Warehouse ID (optional if product has only 1 warehouse, default: null)</param>
        /// <param name="backorderQuantity">Backorder quantity (optional, default: null = không update)</param>
        /// <param name="handlingTime">Handling time for backorder in working days (optional, default: null = không update)</param>
        /// <returns>Update inventory response</returns>
        public static async Task<TikTokUpdateInventoryResponse> UpdateSkuInventoryAsync(
            string productId,
            string skuId,
            int quantity,
            string warehouseId = null,
            int? backorderQuantity = null,
            int? handlingTime = null)
        {
            var request = new TikTokUpdateInventoryRequest
            {
                skus = new List<TikTokUpdateInventorySku>
                {
                    new TikTokUpdateInventorySku
                    {
                        id = skuId,
                        inventory = new List<TikTokUpdateInventoryWarehouse>
                        {
                            new TikTokUpdateInventoryWarehouse
                            {
                                warehouse_id = warehouseId,
                                quantity = quantity,
                                backorder_quantity = backorderQuantity,
                                handling_time = handlingTime
                            }
                        }
                    }
                }
            };

            return await UpdateInventoryAsync(productId, request);
        }

        /// <summary>
        /// Update inventory for multiple SKUs at once (simple overload)
        /// Only updates quantities, ignores warehouse ID, backorder and handling time
        /// Use this for basic batch inventory sync - just update stock quantities
        /// </summary>
        /// <param name="productId">TikTok Shop product ID</param>
        /// <param name="skuQuantities">Dictionary mapping SKU ID to quantity</param>
        /// <returns>Update inventory response</returns>
        public static async Task<TikTokUpdateInventoryResponse> UpdateMultipleSkuInventoriesAsync(
            string productId,
            Dictionary<string, int> skuQuantities)
        {
            if (skuQuantities == null || skuQuantities.Count == 0)
            {
                MyLogger.GetInstance().Error("SKU quantities dictionary is required");
                return null;
            }

            var request = new TikTokUpdateInventoryRequest();

            foreach (var kvp in skuQuantities)
            {
                request.skus.Add(new TikTokUpdateInventorySku
                {
                    id = kvp.Key,
                    inventory = new List<TikTokUpdateInventoryWarehouse>
                    {
                        new TikTokUpdateInventoryWarehouse
                        {
                            warehouse_id = null,  // Null = default warehouse
                            quantity = kvp.Value,
                            backorder_quantity = null,  // Không update backorder
                            handling_time = null  // Không update handling time
                        }
                    }
                });
            }

            return await UpdateInventoryAsync(productId, request);
        }

        /// <summary>
        /// Update inventory for multiple SKUs at once (full version)
        /// Convenience method for batch inventory updates with warehouse details
        /// </summary>
        /// <param name="productId">TikTok Shop product ID</param>
        /// <param name="skuInventories">Dictionary mapping SKU ID to list of warehouse inventories (warehouseId, quantity, backorderQuantity, handlingTime)</param>
        /// <returns>Update inventory response</returns>
        public static async Task<TikTokUpdateInventoryResponse> UpdateMultipleSkuInventoriesAsync(
            string productId,
            Dictionary<string, List<(string warehouseId, int quantity, int? backorderQuantity, int? handlingTime)>> skuInventories)
        {
            if (skuInventories == null || skuInventories.Count == 0)
            {
                MyLogger.GetInstance().Error("SKU inventories dictionary is required");
                return null;
            }

            var request = new TikTokUpdateInventoryRequest();

            foreach (var kvp in skuInventories)
            {
                var sku = new TikTokUpdateInventorySku
                {
                    id = kvp.Key
                };

                foreach (var warehouse in kvp.Value)
                {
                    sku.inventory.Add(new TikTokUpdateInventoryWarehouse
                    {
                        warehouse_id = warehouse.warehouseId,
                        quantity = warehouse.quantity,
                        backorder_quantity = warehouse.backorderQuantity,
                        handling_time = warehouse.handlingTime
                    });
                }

                request.skus.Add(sku);
            }

            return await UpdateInventoryAsync(productId, request);
        }

        #endregion
    }
}
