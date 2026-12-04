using System.Collections.Generic;

namespace MVCPlayWithMe.OpenPlatform.Model.ShopeeApp.ShopeeDiscount
{
    public class ShopeeGetDiscountResponseHTTP : CommonResponseHTTP
    {
        public ShopeeDiscountDetail response { get; set; }
    }

    public class ShopeeDiscountDetail
    {
        public long discount_id { get; set; }

        public string discount_name { get; set; }

        // Trạng thái chương trình giảm giá, vd: ongoing
        public string status { get; set; }

        // Unix timestamp (giây)
        public long start_time { get; set; }

        // Unix timestamp (giây)
        public long end_time { get; set; }

        public List<ShopeeDiscountItem> item_list { get; set; }

        // true: danh sách item còn trang tiếp theo
        public bool more { get; set; }
    }

    public class ShopeeDiscountItem
    {
        public long item_id { get; set; }

        public string item_name { get; set; }

        public int normal_stock { get; set; }

        // Số lượng giữ cho khuyến mại
        public int item_promotion_stock { get; set; }

        // Bằng 0 nếu item có phân loại
        public decimal item_original_price { get; set; }

        // Bằng 0 nếu item có phân loại
        public decimal item_promotion_price { get; set; }

        // Giá sau thuế, chỉ có với shop chịu thuế, -1 nếu không có
        public decimal item_inflated_price_of_original_price { get; set; } = -1;

        public decimal item_inflated_price_of_promotion_price { get; set; } = -1;

        // Giá local (shop cross border), -1 nếu không có
        public decimal item_local_price { get; set; } = -1;

        public decimal item_local_promotion_price { get; set; } = -1;

        public decimal item_local_price_inflated { get; set; } = -1;

        public decimal item_local_promotion_price_inflated { get; set; } = -1;

        public List<ShopeeDiscountModel> model_list { get; set; }

        // Số lượng tối đa được mua với giá khuyến mại
        public int purchase_limit { get; set; }
    }

    public class ShopeeDiscountModel
    {
        public long model_id { get; set; }

        public string model_name { get; set; }

        public int model_normal_stock { get; set; }

        public int model_promotion_stock { get; set; }

        public decimal model_original_price { get; set; }

        public decimal model_promotion_price { get; set; }

        // Giá sau thuế, chỉ có với shop chịu thuế, -1 nếu không có
        public decimal model_inflated_price_of_original_price { get; set; } = -1;

        public decimal model_inflated_price_of_promotion_price { get; set; } = -1;

        // Giá local (shop cross border), -1 nếu không có
        public decimal model_local_price { get; set; } = -1;

        public decimal model_local_promotion_price { get; set; } = -1;

        public decimal model_local_price_inflated { get; set; } = -1;

        public decimal model_local_promotion_price_inflated { get; set; } = -1;
    }
}
