using MVCPlayWithMe.Controllers.ProductSupporting;
using MVCPlayWithMe.General;
using MVCPlayWithMe.Models;
using MVCPlayWithMe.Models.Order;
using MVCPlayWithMe.OpenPlatform;
using MVCPlayWithMe.OpenPlatform.API.CassoInvoiceAPI;
using MVCPlayWithMe.OpenPlatform.API.LazadaAPI;
using MVCPlayWithMe.OpenPlatform.API.ShopeeAPI.ShopeeLogistic;
using MVCPlayWithMe.OpenPlatform.API.ShopeeAPI.ShopeeOrder;
using MVCPlayWithMe.OpenPlatform.API.ShopeeAPI.ShopeePayment;
using MVCPlayWithMe.OpenPlatform.API.TikTokShopAPI;
using MVCPlayWithMe.OpenPlatform.Model;
using MVCPlayWithMe.OpenPlatform.Model.LazadaApp.LazadaNotification;
using MVCPlayWithMe.OpenPlatform.Model.LazadaApp.LazadaOrder;
using MVCPlayWithMe.OpenPlatform.Model.ShopeeApp.ShopeeNotification;
using MVCPlayWithMe.OpenPlatform.Model.ShopeeApp.ShopeeOrder;
using MVCPlayWithMe.OpenPlatform.Model.ShopeeApp.ShopeePayment;
using MVCPlayWithMe.OpenPlatform.Model.TikTokApp;
using MVCPlayWithMe.OpenPlatform.Model.TikTokApp.TikTokNotification;
using MVCPlayWithMe.OpenPlatform.Model.TikTokApp.TikTokOrder;
using MySqlConnector;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using static MVCPlayWithMe.General.Common;

namespace MVCPlayWithMe.Controllers
{
    /// <summary>
    /// Nhận thông báo từ các sàn thương mại điện tử
    /// </summary>
    public class PushMechanismController : Controller
    {
        /// <summary>
        /// Giữ chỗ trong kho khi phát sinh đơn, nên cập nhật lại tồn kho
        /// và số lượng lên các sản phẩm khác trên các nền tảng SHOPEE, TIKI, LAZADA,...
        /// </summary>
        private async Task ShopeeHandleOrderStatusPushAsync(OrderStatusPush orderStatusPush)
        {
            if (orderStatusPush == null) return;

            if(orderStatusPush.status == "TO_CONFIRM_RECEIVE")
            {
                using (MySqlConnection conn = new MySqlConnection(MyMySql.connStr))
                {
                    await conn.OpenAsync();

                    // Insert trạng thái đơn vào danh sách xuất hóa đơn (chỉ insert nếu chưa tồn tại)
                    bool isNewOrder = await EInvoiceMySql.InsertOrderStatusBackgroundAsync(orderStatusPush.ordersn,
                        EECommerceType.SHOPEE, orderStatusPush.status, conn);

                    // Xuất hóa đơn tự động chỉ cho đơn MỚI (tránh duplicate khi sàn gửi notification trùng)
                    if (isNewOrder)
                    {
                        //ShopeeOrderDetail shopeeOrderDetail = await ShopeeGetOrderDetail.ShopeeOrderGetOrderDetailFromOrderSNAsync(orderStatusPush.ordersn);
                        ShopeeEscrowDetail escrowDetail = await ShopeeGetEscrowDetail.ShopeePaymentGetEscrowDetailAsync(orderStatusPush.ordersn);
                        CommonOrder commonOrder = new CommonOrder(escrowDetail);
                        await ShopeeMySql.ShopeeGetMappingOfCommonOrderConnectOutAsync(commonOrder, conn);
                        await CommonCassoInvoiceAPI.IssueInvoiceBackground(commonOrder, conn);
                    }
                }
            }

            // Check status: UNPAID, READY_TO_SHIP, CANCELLED, IN_CANCEL đề phòng miss thông báo.
            // UNPAID, READY_TO_SHIP: thông báo này đến trước sự kiện đóng đơn
            // Những trạng thái khác không xử lý. Ví dụ trạng thái SHIPPED. Khi có 100 đơn hàng, shipper lấy hàng quét liên tục
            // sẽ có 100 thông báo gửi về server cùng lúc, nếu ta không return ở đây có thể gây treo server.
            // Trạng thái PROCESSED khi ta xác nhận 100 đơn cùng lúc cũng có thể gây treo server nên ta cũng không xử lý.
            if (orderStatusPush.status != "UNPAID" &&
                orderStatusPush.status != "READY_TO_SHIP" &&// Phục vụ nhắc âm thanh khi có đơn hỏa tốc
                //orderStatusPush.status != "PROCESSED" &&
                //orderStatusPush.status != "IN_CANCEL" &&
                orderStatusPush.status != "TO_RETURN" && // Shop đưa đơn cho shiper nhưng chưa giao cho khách, khách không còn nhu cầu, trả lại nhà bán
                orderStatusPush.status != "CANCELLED") // Hủy đơn
            {
                return;
            }

            using (MySqlConnection conn = new MySqlConnection(MyMySql.connStr))
            {
                await conn.OpenAsync();

                if(orderStatusPush.status == "TO_RETURN" || 
                orderStatusPush.status == "CANCELLED")
                {
                    // Lưu vào bảng check đơn hủy nhưng đã đóng
                    await ECommerceOrderReturnShopMySql.InsertIfPackedAsync(orderStatusPush.ordersn,
                        EECommerceType.SHOPEE, EOrderType.NORMAL, conn);
                }

                TbEcommerceOrder tbEcommerceOrderLastest = await TikiMySql.GetLastestStatusOfECommerceOrderAsync(
                    orderStatusPush.ordersn,
                    EECommerceType.SHOPEE, conn);

                ECommerceOrderStatus oldStatus = (ECommerceOrderStatus)tbEcommerceOrderLastest.status;

                ECommerceOrderStatus status = ECommerceOrderStatus.BOOKED;
                if (orderStatusPush.status == "CANCELLED" ||
                    orderStatusPush.status == "TO_RETURN")
                {
                    status = ECommerceOrderStatus.UNBOOKED;

                    string trackingNumber = await TikiMySql.GetTrackingNumberFromSNConnectOutAsync(
                        orderStatusPush.ordersn, EECommerceType.SHOPEE, conn);

                    if (string.IsNullOrEmpty(trackingNumber))
                    {
                        trackingNumber = await ShopeeGetTrackingNumber.ShopeeOrderGetTrackingNumberAsync(orderStatusPush.ordersn, string.Empty);
                        await ShopeeMySql.UpdateTrackingNumberToDBConnectOutAsync(orderStatusPush.ordersn, trackingNumber, conn);
                    }
                }

                if (orderStatusPush.status == "READY_TO_SHIP")
                {
                    // Nếu là hỏa tốc và đã được lưu thì cập nhật trạng thái sang ready to ship
                    await TikiMySql.UpdateStatusToReadyToShipTbExpressOrderAsync(orderStatusPush.ordersn, EECommerceType.SHOPEE, conn);
                }

                if (!TikiMySql.IsNeedUpdateQuantityOfProductInWarehouseFromOrderStatus(status, oldStatus))
                {

                    if (orderStatusPush.status == "CANCELLED" && oldStatus == ECommerceOrderStatus.PACKED)
                    {
                        // Đơn đã đóng và bị hủy.
                        // Shopee sẽ tăng số lượng dù có thể đơn đang ở bưu cục mà chưa được quét
                        // do chọn "Gửi bưu cục"nên cần phải cập nhật lại.
                        // Ngủ 10 giây để đảm bảo cập nhật sau Shopee
                        Thread.Sleep(10000);

                        // Lấy sản phẩm trong đơn
                        MyLogger.GetInstance().Info("Update quantity at customer cancel and order has pakcked" + orderStatusPush.ordersn);
                        // Không quan tâm thành công hay thất bại, nếu xịt thì phải chịu
                        await CommonProductSupporting.UpdateQuantityOfProductsInOrder(EECommerceType.SHOPEE, orderStatusPush.ordersn, conn);
                    }
                    return;
                }

                // Có trường hợp nhận được event: UNPAID, CANCELLED rồi nhận lại event: UNPAID.
                // Hoặc UNPAID không nhân được do lỗi, nhận được READY_TO_SHIP rồi lại nhận được UNPAID
                // Ta cần check xem có nhận lại event cũ không bởi thời gian event được sàn ghi nhận.
                if (orderStatusPush.update_time < tbEcommerceOrderLastest.updateTime)
                    return;

                try
                {
                    ShopeeOrderDetail shopeeOrderDetail = await ShopeeGetOrderDetail.ShopeeOrderGetOrderDetailFromOrderSNAsync(orderStatusPush.ordersn);

                    if (shopeeOrderDetail != null)
                    {
                        if (CommonOpenPlatform.IsShopeeExpress(shopeeOrderDetail.checkout_shipping_carrier))
                        {
                            if (orderStatusPush.status == "UNPAID")
                            {
                                await TikiMySql.InsertTbExpressOrderAsync(shopeeOrderDetail.order_sn, EECommerceType.SHOPEE, conn);
                            }
                            else if (orderStatusPush.status == "READY_TO_SHIP")
                            {
                                await TikiMySql.InsertTbExpressOrderAsync(shopeeOrderDetail.order_sn, EECommerceType.SHOPEE, conn);
                                await TikiMySql.UpdateStatusToReadyToShipTbExpressOrderAsync(shopeeOrderDetail.order_sn, EECommerceType.SHOPEE, conn);
                            }
                        }

                        CommonOrder commonOrder = new CommonOrder(shopeeOrderDetail);
                        await ShopeeMySql.ShopeeGetMappingOfCommonOrderConnectOutAsync(commonOrder, conn);

                        MySqlResultState resultState = await TikiMySql.UpdateQuantityOfProductInWarehouseFromOrderConnectOutAsync(
                            commonOrder, status, orderStatusPush.update_time, oldStatus,
                            EECommerceType.SHOPEE, conn);

                        if (resultState != null && resultState.myAnything == 1)
                        {
                            // Cập nhật số lượng sản phẩm khác trên sàn SHOPEE, TIKI, LAZADA. Không quan tâm kết quả thành công hay không
                            await CommonProductSupporting.GetListNeedUpdateQuantityAndUpdate_CoreAsync();
                        }
                    }
                }
                catch (Exception ex)
                {
                    MyLogger.GetInstance().Warn(ex.ToString());
                }
            }
        }

        // Cập nhật trạng thái Item vào db khi có thay đổi
        private async Task ShopeeHandleViolationItemPushAsync(ViolationItemPush violationItemPush)
        {
            if (violationItemPush != null)
            {
                int status = CommonOpenPlatform.ShopeeGetEnumValueFromString(violationItemPush.item_status);
                await ShopeeMySql.UpdateStatusOfItemFromTMDTItemIdAsync(violationItemPush.item_id, status);
            }
        }

        // Giữ chỗ trong kho, nên cập nhật tồn kho và số lượng lên các sản phẩm khác trên sàn TMDT
        private async Task ShopeeHandleBookingStatusPushAsync(ShopeeBookingSatusPushData data)
        {
            try
            {
                if (data.booking_status != "READY_TO_SHIP" &&
                    data.booking_status != "MATCHED" &&
                    data.booking_status != "CANCELLED")
                {
                    return;
                }

                using (MySqlConnection conn = new MySqlConnection(MyMySql.connStr))
                {
                    await conn.OpenAsync();

                    if (data.booking_status == "CANCELLED")
                    {
                        // Lưu vào bảng check đơn hủy nhưng đã đóng
                        await ECommerceOrderReturnShopMySql.InsertIfPackedAsync(data.booking_sn,
                            EECommerceType.SHOPEE, EOrderType.BOOKING, conn);
                    }

                    ECommerceOrderStatus status = ECommerceOrderStatus.BOOKED;
                    ECommerceOrderStatus oldStatus = ECommerceOrderStatus.DONT_EXIST;
                    if (data.booking_status == "READY_TO_SHIP"
                        || data.booking_status == "CANCELLED")
                    {
                        TbEcommerceOrder tbEcommerceBookingLastest = await TikiMySql.GetLastestStatusOfECommerceBookingAsync(
                            data.booking_sn, EECommerceType.SHOPEE, conn);

                        oldStatus = (ECommerceOrderStatus)tbEcommerceBookingLastest.status;

                        status = ECommerceOrderStatus.BOOKED;
                        if (data.booking_status == "CANCELLED")
                        {
                            status = ECommerceOrderStatus.UNBOOKED;

                            string trackingNumber = await TikiMySql.GetBookingTrackingNumberFromSNConnectOutAsync(
                                data.booking_sn, EECommerceType.SHOPEE, conn);

                            if (string.IsNullOrEmpty(trackingNumber))
                            {
                                trackingNumber = await ShopeeGetTrackingNumber.ShopeeGetBookingTrackingNumberAsync(data.booking_sn);
                                await ShopeeMySql.UpdateBookingTrackingNumberToDBConnectOutAsync(data.booking_sn, trackingNumber, conn);
                            }
                        }

                        if (oldStatus == status ||
                            (status == ECommerceOrderStatus.BOOKED && oldStatus == ECommerceOrderStatus.PACKED) ||
                            (status == ECommerceOrderStatus.UNBOOKED && oldStatus == ECommerceOrderStatus.PACKED))
                        {
                            return;
                        }
                    }

                    ShopeeBookingDetail detail =
                        await ShopeeGetBookingDetail.ShopeeOrderGetBookingDetailFromBookingSNAsync(data.booking_sn);
                    if (detail == null) return;

                    CommonOrder commonOrder = new CommonOrder(detail);

                    if (data.booking_status == "MATCHED")
                    {
                        // Đã có đơn hàng được matched, vì khi đơn hàng sinh ra,
                        // (log ở trạng thái UNPAID chưa có booking được matched)
                        // thì đã trừ kho nên giờ cần trả lại hàng về kho

                        // Chờ 120 giây vì có thể shopee vừa gửi push thay đổi trạng thái đơn hàng
                        await Task.Delay(120000);
                        await TikiMySql.ReturnQuantityOfOrderMatchedBookingAsync(commonOrder, EECommerceType.SHOPEE, conn);
                        await CommonProductSupporting.GetListNeedUpdateQuantityAndUpdate_CoreAsync();
                        return;
                    }

                    await ShopeeMySql.ShopeeGetMappingOfCommonOrderConnectOutAsync(commonOrder, conn);

                    MySqlResultState resultState = await TikiMySql.UpdateQuantityOfProductInWarehouseFromBookingConnectOutAsync(
                        commonOrder, status, data.update_time, oldStatus,
                        EECommerceType.SHOPEE, conn);

                    if (resultState != null && resultState.myAnything == 1)
                    {
                        // Cập nhật số lượng sản phẩm khác trên sàn SHOPEE, TIKI, LAZADA. Không quan tâm kết quả thành công hay không
                        await CommonProductSupporting.GetListNeedUpdateQuantityAndUpdate_CoreAsync();
                    }
                }
            }
            catch (Exception ex)
            {
                MyLogger.GetInstance().Warn(ex.ToString());
            }
        }

        private async Task ShopeeHandleReturnPushAsync(ShopeeReturnUpdatesPushData returnPushData)
        {
            if (returnPushData == null) return;

            // Lưu/cập nhật trạng thái đơn vào danh sách cần điều chỉnh/hủy hóa đơn đã xuất do khách trả hàng hoàn tiền
            await ECommerceOrderCheckInvoiceMySql.InsertOrIgnoreAsync(returnPushData.order_sn,
                EECommerceType.SHOPEE);
        }

        public async Task ThreadShopeeNotificationsAsync(string requestBody)
        {
            try
            {
                MyLogger.GetInstance().Info("ThreadShopeeNotifications get notification");
                MyLogger.GetInstance().Info(requestBody);

                if (string.IsNullOrEmpty(requestBody)) return;

                JObject obj = JObject.Parse(requestBody);
                int code = obj["code"] != null ? (int)obj["code"] : -1;
                if (code == -1)
                {
                    MyLogger.GetInstance().Info("Cant get code from requestBody");
                    return;
                }

                // order_status_push: Lấy thay đổi trạng thái đơn hàng
                if (code == 3)
                {
                    OrderStatusPush orderStatusPush = JsonConvert.DeserializeObject<OrderStatusPush>(obj["data"].ToString());
                    await ShopeeHandleOrderStatusPushAsync(orderStatusPush);
                }
                else if (code == 16)
                {
                    // violation_item_push
                    ViolationItemPush violationItemPush = JsonConvert.DeserializeObject<ViolationItemPush>(obj["data"].ToString());
                    await ShopeeHandleViolationItemPushAsync(violationItemPush);
                }
                else if (code == 23)
                {
                    // booking_status_push
                    ShopeeBookingSatusPushData data = JsonConvert.DeserializeObject<ShopeeBookingSatusPushData>(obj["data"].ToString());
                    await ShopeeHandleBookingStatusPushAsync(data);
                }
                else if(code == 29)
                {
                    //return_updates_push
                    ShopeeReturnUpdatesPushData data = JsonConvert.DeserializeObject<ShopeeReturnUpdatesPushData>(obj["data"].ToString());
                    await ShopeeHandleReturnPushAsync(data);
                }
            }
            catch (Exception ex)
            {
                MyLogger.GetInstance().Warn("ThreadShopeeNotifications calling " + ex.ToString());
            }
        }

        // Test với:
        // POST https://voibenho.com/PushMechanism/ShopeeNotifications
        // {"msg_id":"275d49be9b484e63a5cba42115815b4a","data":{"completed_scenario":"","items":[],"ordersn":"2503119YA2XB8B","status":"PROCESSED","update_time":1741645463},"shop_id":137637267,"code":3,"timestamp":1741645463}
        [HttpPost]
        public string ShopeeNotifications()
        {
            try
            {
                string requestBody;
                using (var reader = new StreamReader(Request.InputStream))
                {
                    requestBody = reader.ReadToEnd();
                }

                // Đẩy công việc async vào nền, trả 200 ngay lập tức
                Task.Run(async () => await ThreadShopeeNotificationsAsync(requestBody));
            }
            catch (Exception ex)
            {
                MyLogger.GetInstance().Warn("ShopeeNotifications calling " + ex.ToString());
            }

            Response.StatusCode = 200;
            return string.Empty;
        }

        private async Task LazadaHandleReverseOrderPushAsync(LazadaReverseOrderPush reverseOrderPush)
        {
            if (reverseOrderPush == null) return;

            try
            {
                MyLogger.GetInstance().Info($"Lazada Reverse Order Push: trade_order_id={reverseOrderPush.trade_order_id}, reverse_order_id={reverseOrderPush.reverse_order_id}, status={reverseOrderPush.reverse_status}");

                if (reverseOrderPush.reverse_status == LazadaReverseStatus.REFUND_SUCCESS ||
                    reverseOrderPush.reverse_status == LazadaReverseStatus.RTM_RECEIVE_ITEM)
                {
                    // TODO: Thêm logic xử lý chi tiết cho reverse order
                    // Lưu/cập nhật trạng thái đơn vào danh sách cần điều chỉnh/hủy hóa đơn đã xuất
                    await ECommerceOrderCheckInvoiceMySql.InsertOrIgnoreAsync(
                    reverseOrderPush.trade_order_id.ToString(),
                    EECommerceType.LAZADA);
                }
            }
            catch (Exception ex)
            {
                MyLogger.GetInstance().Warn($"LazadaHandleReverseOrderPushAsync exception: {ex}");
            }
        }

        private async Task LazadaHandleOrderStatusPushAsync(LazadaOrderStatusPush orderStatusPush)
        {
            if (orderStatusPush == null) return;

            if (orderStatusPush.order_status == "delivered")
            {
                using (MySqlConnection conn = new MySqlConnection(MyMySql.connStr))
                {
                    await conn.OpenAsync();
                    // Insert trạng thái đơn vào danh sách xuất hóa đơn (chỉ insert nếu chưa tồn tại)
                    bool isNewOrder = await EInvoiceMySql.InsertOrderStatusBackgroundAsync(orderStatusPush.trade_order_id,
                    EECommerceType.LAZADA, orderStatusPush.order_status, conn);

                    // Xuất hóa đơn tự động chỉ cho đơn MỚI (tránh duplicate khi sàn gửi notification trùng)
                    if (isNewOrder)
                    {
                        long order_id = Common.ConvertStringToInt64(orderStatusPush.trade_order_id);
                        if (order_id < 0) return;
                        List<LazadaOrderItem> orderItems = await LazadaOrderAPI.LazadaGetOrderItemsAsync(order_id);
                        if (orderItems.Count != 0)
                        {
                            LazadaOrder order = new LazadaOrder();
                            order.order_id = orderItems[0].order_id;
                            order.orderItems = orderItems;

                            CommonOrder commonOrder = new CommonOrder(order);
                            await LazadaMySql.LazadaGetMappingOfCommonOrderConnectOutAsync(commonOrder, conn);
                            await CommonCassoInvoiceAPI.IssueInvoiceBackground(commonOrder, conn);
                        }
                    }
                }
            }

            // Possible values are unpaid, pending, canceled, ready_to_ship,
            // delivered, returned, shipped , failed, topack,toship,shipping and lost
            // Check status: unpaid, pending, topack, canceled đề phòng miss thông báo.
            if (orderStatusPush.order_status != "unpaid" &&
                orderStatusPush.order_status != "pending" &&
                orderStatusPush.order_status != "canceled")
            {
                return;
            }

            using (MySqlConnection conn = new MySqlConnection(MyMySql.connStr))
            {
                await conn.OpenAsync();

                if (orderStatusPush.order_status == "canceled")
                {
                    // Lưu vào bảng check đơn hủy nhưng đã đóng
                    await ECommerceOrderReturnShopMySql.InsertIfPackedAsync(orderStatusPush.order_status,
                        EECommerceType.LAZADA, EOrderType.NORMAL,  conn);
                }

                TbEcommerceOrder tbEcommerceOrderLastest = await TikiMySql.GetLastestStatusOfECommerceOrderAsync(
                    orderStatusPush.trade_order_id,
                    EECommerceType.LAZADA, conn);

                ECommerceOrderStatus oldStatus = (ECommerceOrderStatus)tbEcommerceOrderLastest.status;

                ECommerceOrderStatus status = ECommerceOrderStatus.BOOKED;
                if (orderStatusPush.order_status == "canceled")
                {
                    status = ECommerceOrderStatus.UNBOOKED;
                }

                if (!TikiMySql.IsNeedUpdateQuantityOfProductInWarehouseFromOrderStatus(status, oldStatus))
                    return;

                // Ta cần check xem có nhận lại event cũ, duplicate không bởi thời gian event được sàn ghi nhận.
                if (orderStatusPush.status_update_time <= tbEcommerceOrderLastest.updateTime)
                    return;

                try
                {
                    long order_id = Common.ConvertStringToInt64(orderStatusPush.trade_order_id);
                    if (order_id < 0) return;

                    List<LazadaOrderItem> orderItems = await LazadaOrderAPI.LazadaGetOrderItemsAsync(order_id);
                    if (orderItems.Count != 0)
                    {
                        LazadaOrder order = new LazadaOrder();
                        order.order_id = orderItems[0].order_id;
                        order.orderItems = orderItems;

                        CommonOrder commonOrder = new CommonOrder(order);
                        await LazadaMySql.LazadaGetMappingOfCommonOrderConnectOutAsync(commonOrder, conn);

                        MySqlResultState resultState = await TikiMySql.UpdateQuantityOfProductInWarehouseFromOrderConnectOutAsync(
                            commonOrder, status, orderStatusPush.status_update_time, oldStatus,
                            EECommerceType.LAZADA, conn);

                        if (resultState != null && resultState.myAnything == 1)
                        {
                            // Cập nhật số lượng sản phẩm khác trên sàn SHOPEE, TIKI, LAZADA. Không quan tâm kết quả thành công hay không
                            await CommonProductSupporting.GetListNeedUpdateQuantityAndUpdate_CoreAsync();
                        }
                    }
                }
                catch (Exception ex)
                {
                    MyLogger.GetInstance().Warn(ex.ToString());
                }
            }
        }

        public async Task ThreadLazadaNotificationsAsync(string requestBody)
        {
            try
            {
                MyLogger.GetInstance().Info("ThreadLazadaNotifications get notification");
                MyLogger.GetInstance().Info(requestBody);

                if (string.IsNullOrEmpty(requestBody)) return;

                JObject obj = JObject.Parse(requestBody);
                int message_type = obj["message_type"] != null ? (int)obj["message_type"] : -1;
                if (message_type == -1)
                {
                    MyLogger.GetInstance().Info("Lazada cant get message_type from requestBody");
                    return;
                }

                // message_type == 0: Webhook API Trade Order Notifications - Lấy thay đổi trạng thái đơn hàng
                if (message_type == 0)
                {
                    // Thực tế ghi log thấy lazada đang duplicate thông báo cùng thời điểm(bắn quá nhiều notification giống nhau ở cùng thời điểm)
                    // Vì cùng thời điểm nên chưa kịp lưu thông tin vào db, làm trừ kho hơn một lần
                    // Giải quyết: Ngay lập tức lấy trade_order_id id, status_update_time và so sánh với biến cũ
                    LazadaOrderStatusPush orderStatusPush = JsonConvert.DeserializeObject<LazadaOrderStatusPush>(obj["data"].ToString());
                    await LazadaHandleOrderStatusPushAsync(orderStatusPush);
                }
                // message_type == 10: Reverse Order Notifications - Thông báo trả hàng/hoàn tiền
                // TODO: Xác nhận message_type cho reverse order từ Lazada documentation
                else if (message_type == 10)
                {
                    LazadaReverseOrderPush reverseOrderPush = JsonConvert.DeserializeObject<LazadaReverseOrderPush>(obj["data"].ToString());
                    await LazadaHandleReverseOrderPushAsync(reverseOrderPush);
                }
            }
            catch (Exception ex)
            {
                MyLogger.GetInstance().Warn("ThreadLazadaNotifications calling " + ex.ToString());
            }
        }

        // Test với:
        // POST https://voibenho.com/PushMechanism/LazadaNotifications
        //
        [HttpPost]
        public string LazadaNotifications()
        {
            try
            {
                string requestBody;
                using (var reader = new StreamReader(Request.InputStream))
                {
                    requestBody = reader.ReadToEnd();
                }

                // Đẩy công việc async vào nền, trả 200 ngay lập tức
                Task.Run(async () => await ThreadLazadaNotificationsAsync(requestBody));
            }
            catch (Exception ex)
            {
                MyLogger.GetInstance().Warn("LazadaNotifications calling " + ex.ToString());
            }

            Response.StatusCode = 200;
            return string.Empty;
        }

        /// <summary>
        /// Xử lý thông báo thay đổi trạng thái Return/Refund của TikTok Shop
        /// Lưu/cập nhật trạng thái đơn vào danh sách cần điều chỉnh/hủy hóa đơn đã xuất do khách trả hàng hoàn tiền
        /// </summary>
        private async Task TikTokHandleReturnStatusPushAsync(TikTokReturnStatusPushData returnPushData)
        {
            if (returnPushData == null) return;

            try
            {
                MyLogger.GetInstance().Info($"TikTok Return Status Push: order_id={returnPushData.order_id}, return_id={returnPushData.return_id}, status={returnPushData.return_status}");

                if (returnPushData.return_status == TikTokReturnStatus.RETURN_OR_REFUND_REQUEST_SUCCESS ||
                    returnPushData.return_status == TikTokReturnStatus.RETURN_OR_REFUND_REQUEST_COMPLETE)
                {
                    // Lưu/cập nhật trạng thái đơn vào danh sách cần điều chỉnh/hủy hóa đơn đã xuất do khách trả hàng hoàn tiền
                    // Tương tự logic Shopee
                    await ECommerceOrderCheckInvoiceMySql.InsertOrIgnoreAsync(
                        returnPushData.order_id,
                        EECommerceType.TIKTOK);
                }
            }
            catch (Exception ex)
            {
                MyLogger.GetInstance().Warn($"TikTokHandleReturnStatusPushAsync exception: {ex}");
            }
        }

        /// <summary>
        /// Xử lý thông báo thay đổi trạng thái đơn hàng TikTok Shop
        /// Giữ chỗ trong kho khi phát sinh đơn, nên cập nhật lại tồn kho
        /// và số lượng lên các sản phẩm khác trên các nền tảng SHOPEE, TIKI, LAZADA
        /// </summary>
        private async Task TikTokHandleOrderStatusPushAsync(TikTokOrderStatusPushData orderStatusPush)
        {
            if (orderStatusPush == null) return;

            // Xuất hóa đơn tự động khi đơn hoàn thành (DELIVERED/COMPLETED)
            if (orderStatusPush.order_status == TikTokOrderStatus.DELIVERED )
            {
                using (MySqlConnection conn = new MySqlConnection(MyMySql.connStr))
                {
                    await conn.OpenAsync();

                    // Insert trạng thái đơn vào danh sách xuất hóa đơn (chỉ insert nếu chưa tồn tại)
                    bool isNewOrder = await EInvoiceMySql.InsertOrderStatusBackgroundAsync(orderStatusPush.order_id,
                        EECommerceType.TIKTOK, orderStatusPush.order_status, conn);

                    // Xuất hóa đơn tự động chỉ cho đơn MỚI (tránh duplicate khi sàn gửi notification trùng)
                    if (isNewOrder)
                    {
                        // TODO: Implement TikTok order detail fetch and invoice generation
                        var orderDetail = await TikTokShopOrderAPI.TikTokGetOrderDetailAsync(orderStatusPush.order_id);
                        CommonOrder commonOrder = new CommonOrder(orderDetail);
                        await TikTokMySql.TikTokGetMappingOfCommonOrderConnectOutAsync(commonOrder, conn);
                        await CommonCassoInvoiceAPI.IssueInvoiceBackground(commonOrder, conn);
                    }
                }
            }

            // Check status: UNPAID, AWAITING_SHIPMENT, CANCELLED đề phòng miss thông báo
            // UNPAID: đơn chưa thanh toán - cần trừ kho dự trữ
            // AWAITING_SHIPMENT: đơn chờ gửi hàng - đã thanh toán, chờ ship
            // CANCELLED: đơn hủy - cần hoàn kho
            // Các trạng thái khác không xử lý để tránh quá tải server khi có nhiều thông báo đồng thời
            if (orderStatusPush.order_status != TikTokOrderStatus.UNPAID &&
                orderStatusPush.order_status != TikTokOrderStatus.ON_HOLD &&
                orderStatusPush.order_status != TikTokOrderStatus.AWAITING_SHIPMENT &&
                orderStatusPush.order_status != TikTokOrderStatus.CANCELLED)
            {
                return;
            }

            using (MySqlConnection conn = new MySqlConnection(MyMySql.connStr))
            {
                await conn.OpenAsync();

                if (orderStatusPush.order_status == TikTokOrderStatus.CANCELLED)
                {
                    // Lưu vào bảng check đơn hủy nhưng đã đóng
                    await ECommerceOrderReturnShopMySql.InsertIfPackedAsync(orderStatusPush.order_id,
                        EECommerceType.TIKTOK, EOrderType.NORMAL, conn);
                }

                // Lấy trạng thái cuối cùng của đơn trong DB
                TbEcommerceOrder tbEcommerceOrderLastest = await TikiMySql.GetLastestStatusOfECommerceOrderAsync(
                    orderStatusPush.order_id,
                    EECommerceType.TIKTOK, conn);

                ECommerceOrderStatus oldStatus = (ECommerceOrderStatus)tbEcommerceOrderLastest.status;

                // Xác định trạng thái mới
                ECommerceOrderStatus status = ECommerceOrderStatus.BOOKED;
                if (orderStatusPush.order_status == TikTokOrderStatus.CANCELLED)
                {
                    status = ECommerceOrderStatus.UNBOOKED;
                }

                // Kiểm tra xem có cần update quantity không
                if (!TikiMySql.IsNeedUpdateQuantityOfProductInWarehouseFromOrderStatus(status, oldStatus))
                {
                    if (orderStatusPush.order_status == TikTokOrderStatus.CANCELLED &&
                        oldStatus == ECommerceOrderStatus.PACKED)
                    {
                        // Đơn đã đóng và bị hủy - cần cập nhật lại quantity
                        // Ngủ 10 giây để đảm bảo cập nhật sau TikTok
                        Thread.Sleep(10000);

                        MyLogger.GetInstance().Info("TikTok: Update quantity at customer cancel and order has packed - " + orderStatusPush.order_id);
                        await CommonProductSupporting.UpdateQuantityOfProductsInOrder(EECommerceType.TIKTOK, orderStatusPush.order_id, conn);
                    }
                    return;
                }

                // Check xem có nhận lại event cũ không (bởi thời gian event được sàn ghi nhận)
                if (orderStatusPush.update_time <= tbEcommerceOrderLastest.updateTime)
                    return;

                try
                {
                    // Lấy chi tiết đơn hàng từ TikTok Shop
                    TikTokOrder orderDetail = await TikTokShopOrderAPI.TikTokGetOrderDetailAsync(orderStatusPush.order_id);

                    if (orderDetail != null)
                    {
                        // TODO: Implement CommonOrder constructor for TikTokOrder
                        CommonOrder commonOrder = new CommonOrder(orderDetail);
                        await TikTokMySql.TikTokGetMappingOfCommonOrderConnectOutAsync(commonOrder, conn);

                        MySqlResultState resultState = await TikiMySql.UpdateQuantityOfProductInWarehouseFromOrderConnectOutAsync(
                            commonOrder, status, orderStatusPush.update_time, oldStatus,
                            EECommerceType.TIKTOK, conn);

                        if (resultState != null && resultState.myAnything == 1)
                        {
                            // Cập nhật số lượng sản phẩm khác trên sàn SHOPEE, TIKI, LAZADA
                            await CommonProductSupporting.GetListNeedUpdateQuantityAndUpdate_CoreAsync();
                        }

                        MyLogger.GetInstance().Info($"TikTok order status push handled: {orderStatusPush.order_id} - {orderStatusPush.order_status}");
                    }
                }
                catch (Exception ex)
                {
                    MyLogger.GetInstance().Warn("TikTokHandleOrderStatusPushAsync exception: " + ex.ToString());
                }
            }
        }

        public async Task ThreadTikTokNotificationsAsync(string requestBody)
        {
            try
            {
                MyLogger.GetInstance().Info("ThreadTikTokNotifications get notification");
                MyLogger.GetInstance().Info(requestBody);

                if (string.IsNullOrEmpty(requestBody)) return;

                JObject obj = JObject.Parse(requestBody);
                int type = obj["type"] != null ? (int)obj["type"] : -1;
                if (type == -1)
                {
                    MyLogger.GetInstance().Info("TikTok: cant get type from requestBody");
                    return;
                }

                // type = 1: Order Status Change notification
                if (type == 1)
                {
                    TikTokOrderStatusPushData orderStatusPush = JsonConvert.DeserializeObject<TikTokOrderStatusPushData>(obj["data"].ToString());
                    await TikTokHandleOrderStatusPushAsync(orderStatusPush);
                }
                // type = 12: Return Status Change notification (RETURN_STATUS_CHANGE webhook event)
                else if (type == 12)
                {
                    TikTokReturnStatusPushData returnStatusPush = JsonConvert.DeserializeObject<TikTokReturnStatusPushData>(obj["data"].ToString());
                    await TikTokHandleReturnStatusPushAsync(returnStatusPush);
                }
                // TODO: Handle other notification types when needed
                // type = 2: Product status change
                // type = 3: Recipient address update
                // type = 4: Package update
                // etc.
            }
            catch (Exception ex)
            {
                MyLogger.GetInstance().Warn("ThreadTikTokNotifications calling " + ex.ToString());
            }
        }

        /// <summary>
        /// TikTok Shop Webhook Endpoint
        /// Nhận thông báo từ TikTok Shop về thay đổi trạng thái đơn hàng và các sự kiện khác
        /// </summary>
        /// <returns>200 OK response</returns>
        /// Test với:
        /// POST https://voibenho.com/PushMechanism/TikTokNotifications
        /// {"type":1,"tts_notification_id":"7380066284010030890","shop_id":"7495540735365777507","timestamp":1718305585,"data":{"is_on_hold_order":true,"order_id":"576653688135258178","order_status":"UNPAID","update_time":1718305585}}
        [HttpPost]
        public string TikTokNotifications()
        {
            try
            {
                string requestBody;
                using (var reader = new StreamReader(Request.InputStream))
                {
                    requestBody = reader.ReadToEnd();
                }

                // Đẩy công việc async vào nền, trả 200 ngay lập tức
                Task.Run(async () => await ThreadTikTokNotificationsAsync(requestBody));
            }
            catch (Exception ex)
            {
                MyLogger.GetInstance().Warn("TikTokNotifications calling " + ex.ToString());
            }

            Response.StatusCode = 200;
            return string.Empty;
        }
    }
}
