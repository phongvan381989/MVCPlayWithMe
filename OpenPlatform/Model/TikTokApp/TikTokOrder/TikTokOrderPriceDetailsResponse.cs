using System.Collections.Generic;

namespace MVCPlayWithMe.OpenPlatform.Model.TikTokApp.TikTokOrder
{
    /// <summary>
    /// TikTok Shop Get Order Price Details Response
    /// API: GET /order/202407/orders/{order_id}/price_detail
    /// </summary>
    public class TikTokOrderPriceDetailsResponse : TikTokCommonResponse
    {
        public TikTokOrderPriceData data { get; set; }

        public bool IsSuccess()
        {
            return code == 0;
        }
    }

    /// <summary>
    /// Order price details data
    /// Contains both order-level and line-item-level pricing
    /// </summary>
    public class TikTokOrderPriceData
    {
        /// <summary>
        /// Currency Type. Three-letter code (ISO 4217)
        /// </summary>
        public string currency { get; set; }

        /// <summary>
        /// COD fee charged by shipping aggregators (Saudi Arabia only)
        /// </summary>
        public string cod_fee { get; set; }

        /// <summary>
        /// COD fee including tax (Saudi Arabia only)
        /// </summary>
        public string cod_fee_net_amount { get; set; }

        /// <summary>
        /// Total distance fee for Horizon+ Program (Indonesia only)
        /// </summary>
        public string distance_fee { get; set; }

        /// <summary>
        /// Distance shipping fee for Horizon+ Program (Indonesia only)
        /// </summary>
        public string distance_shipping_fee { get; set; }

        /// <summary>
        /// Price after tax
        /// </summary>
        public string net_price_amount { get; set; }

        /// <summary>
        /// Payment from buyer = sku_sale_price + shipping_sale_price + tax_amount + small_order_fee
        /// </summary>
        public string payment { get; set; }

        /// <summary>
        /// Original shipping price
        /// </summary>
        public string shipping_list_price { get; set; }

        /// <summary>
        /// Promotional shipping price = shipping_list_price - shipping_fee_deduction_seller - shipping_fee_deduction_platform
        /// </summary>
        public string shipping_sale_price { get; set; }

        /// <summary>
        /// Shipping discount covered by platform
        /// </summary>
        public string shipping_fee_deduction_platform { get; set; }

        /// <summary>
        /// Shipping discount covered by seller
        /// </summary>
        public string shipping_fee_deduction_seller { get; set; }

        /// <summary>
        /// Platform voucher type for shipping discount
        /// 1010000 = PLATFORM_NEW_USER
        /// 1020000 = SELLER_SKU_PRICE
        /// 1030000 = PLATFORM_FREE_SHIPPING
        /// </summary>
        public string shipping_fee_deduction_platform_voucher { get; set; }

        /// <summary>
        /// Total MSRP price of products
        /// </summary>
        public string sku_list_price { get; set; }

        /// <summary>
        /// Total promotional sale price = sku_list_price - subtotal_deduction_seller - subtotal_deduction_platform
        /// </summary>
        public string sku_sale_price { get; set; }

        /// <summary>
        /// Original sku list price of gift product (with tax)
        /// </summary>
        public string sku_gift_net_price { get; set; }

        /// <summary>
        /// Original sku list price of gift product
        /// </summary>
        public string sku_gift_original_price { get; set; }

        /// <summary>
        /// Total promotional sale price including tax = sku_sale_price + subtotal_tax_amount
        /// </summary>
        public string subtotal { get; set; }

        /// <summary>
        /// Platform price discount on product
        /// </summary>
        public string subtotal_deduction_platform { get; set; }

        /// <summary>
        /// Seller price discount on product
        /// </summary>
        public string subtotal_deduction_seller { get; set; }

        /// <summary>
        /// Total tax amount on product
        /// </summary>
        public string subtotal_tax_amount { get; set; }

        /// <summary>
        /// Total tax amount = subtotal_tax_amount + shipping_fee_tax + cod_fee_tax
        /// </summary>
        public string tax_amount { get; set; }

        /// <summary>
        /// Tax rate
        /// </summary>
        public string tax_rate { get; set; }

        /// <summary>
        /// Total original price = sku_list_price + shipping_list_price
        /// </summary>
        public string total { get; set; }

        /// <summary>
        /// Platform voucher type for product discount
        /// 1010000 = PLATFORM_NEW_USER
        /// 1020000 = SELLER_SKU_PRICE
        /// 1030000 = PLATFORM_FREE_SHIPPING
        /// </summary>
        public string voucher_deduction_platform { get; set; }

        /// <summary>
        /// Seller voucher type for product discount
        /// 1010000 = PLATFORM_NEW_USER
        /// 1020000 = SELLER_SKU_PRICE
        /// 1030000 = PLATFORM_FREE_SHIPPING
        /// </summary>
        public string voucher_deduction_seller { get; set; }

        /// <summary>
        /// Small order fee (Thailand market)
        /// </summary>
        public string small_order_fee { get; set; }

        /// <summary>
        /// Seller-funded product promotions
        /// Contains details of product promotions funded by seller
        /// </summary>
        public List<TikTokPromotion> seller_funded_product_promotions { get; set; }

        /// <summary>
        /// Seller-funded shipping promotions
        /// Contains details of shipping promotions funded by seller
        /// </summary>
        public List<TikTokPromotion> seller_funded_shipping_promotions { get; set; }

        /// <summary>
        /// Line item price details
        /// Each object has same structure as parent (minus line_items)
        /// </summary>
        public List<TikTokOrderLineItemPriceData> line_items { get; set; }
    }

    /// <summary>
    /// Line item price details
    /// Same structure as TikTokOrderPriceData but for individual line item
    /// </summary>
    public class TikTokOrderLineItemPriceData
    {
        /// <summary>
        /// Corresponding line_item id
        /// </summary>
        public string id { get; set; }

        public string currency { get; set; }
        public string cod_fee { get; set; }
        public string cod_fee_amount { get; set; }
        public string distance_fee { get; set; }
        public string distance_shipping_fee { get; set; }
        public string net_price_amount { get; set; }
        public string payment { get; set; }
        public string shipping_list_price { get; set; }
        public string shipping_sale_price { get; set; }
        public string shipping_fee_deduction_platform { get; set; }
        public string shipping_fee_deduction_seller { get; set; }
        public string shipping_fee_deduction_platform_voucher { get; set; }
        public string sku_list_price { get; set; }
        public string sku_sale_price { get; set; }
        public string sku_gift_net_price { get; set; }
        public string sku_gift_original_price { get; set; }
        public string subtotal { get; set; }
        public string subtotal_deduction_platform { get; set; }
        public string subtotal_deduction_seller { get; set; }
        public string subtotal_tax_amount { get; set; }
        public string tax_amount { get; set; }
        public string tax_rate { get; set; }
        public string total { get; set; }
        public string voucher_deduction_platform { get; set; }
        public string voucher_deduction_seller { get; set; }
        public string small_order_fee { get; set; }
        public List<TikTokPromotion> seller_funded_product_promotions { get; set; }
        public List<TikTokPromotion> seller_funded_shipping_promotions { get; set; }
    }

    /// <summary>
    /// Promotion details (seller-funded or platform-funded)
    /// </summary>
    public class TikTokPromotion
    {
        /// <summary>
        /// Promotion ID
        /// </summary>
        public string id { get; set; }

        /// <summary>
        /// Promotion name
        /// </summary>
        public string name { get; set; }

        /// <summary>
        /// Promotion type
        /// </summary>
        public string type { get; set; }

        /// <summary>
        /// Discount amount
        /// </summary>
        public string discount_amount { get; set; }

        /// <summary>
        /// Promotion description
        /// </summary>
        public string description { get; set; }
    }
}
