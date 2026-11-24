using MVCPlayWithMe.General;
using MVCPlayWithMe.Models;
using MVCPlayWithMe.Models.ProductModel;
using MySqlConnector;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MVCPlayWithMe.OpenPlatform.Model.TikTokApp
{
    // Xử lý db liên quan đến TikTok Item, model, mapping
    public class TikTokMySql
    {
        // -2 nếu tMDTItemId đã tồn tại, -1 nếu có lỗi</returns>
        public static async Task<long> InserttbTikTokItemAsync(CommonItem item, MySqlConnection conn)
        {
            long id = 0;

            try
            {
                using (MySqlCommand cmd = new MySqlCommand("st_tbTikTokItem_Insert", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@inTMDTItemId", item.itemId);
                    cmd.Parameters.AddWithValue("@inName", item.name);

                    cmd.Parameters.AddWithValue("@inStatus", item.bActive ? 0 : 1);
                    cmd.Parameters.AddWithValue("@inImage", item.imageSrc);
                    cmd.Parameters.AddWithValue("@inDetail", item.detail);

                    object scalarResult = await cmd.ExecuteScalarAsync();
                    id = Convert.ToInt64(scalarResult);
                }
            }
            catch (Exception ex)
            {
                MyLogger.GetInstance().Warn(ex.ToString());
                id = -1;
            }

            return id;
        }

        //-2 nếu tMDTTikTokModelId đã tồn tại, -1 nếu có lỗi</returns>
        public static async Task<long> InserttbTikTokModelAsync(long itemId, CommonModel model, MySqlConnection conn)
        {
            MyLogger.GetInstance().Warn("Start InserttbTikTokModel");
            MyLogger.GetInstance().Warn("itemId: " + itemId.ToString());
            MyLogger.GetInstance().Warn("tMDTModelId: " + model.modelId.ToString());
            long id = 0;

            try
            {
                using (MySqlCommand cmd = new MySqlCommand("st_tbTikTokModel_Insert", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@inItemId", itemId);
                    cmd.Parameters.AddWithValue("@inTMDTModelId", model.modelId);
                    cmd.Parameters.AddWithValue("@inName", model.name);

                    cmd.Parameters.AddWithValue("@inStatus", model.bActive ? 0 : 1);
                    cmd.Parameters.AddWithValue("@inImage", model.imageSrc);
                    cmd.Parameters.AddWithValue("@inSellerSku", model.sellerSku);

                    object scalarResult = await cmd.ExecuteScalarAsync();
                    id = Convert.ToInt64(scalarResult);
                }
            }
            catch (Exception ex)
            {
                MyLogger.GetInstance().Warn(ex.ToString());
                id = -1;
            }

            return id;
        }

        // Insert mapping của model mới, và model chỉ mapping với 1 sản phẩm
        public static async Task<MySqlResultState> TikTokInsertNewMappingOneOfModelAsync(long modelId,
            int productId,
            int quantity,
            MySqlConnection conn)
        {
            MySqlResultState result = new MySqlResultState();
            try
            {
                using (MySqlCommand cmd = new MySqlCommand("st_tbTikTokMapping_Insert", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@inModelId", modelId);
                    cmd.Parameters.AddWithValue("@inProductId", productId);
                    cmd.Parameters.AddWithValue("@inProductQuantity", quantity);
                    await cmd.ExecuteNonQueryAsync();
                }
            }
            catch (Exception ex)
            {
                Common.SetResultException(ex, result);
            }
            return result;
        }

        public static async Task TikTokUpdateStatusOfItemToDbConnectOutAsync(
            CommonItem commonItem,
            MySqlConnection conn)
        {
            try
            {
                // Cập nhật source của item
                using (MySqlCommand cmd = new MySqlCommand(
                    @"UPDATE tb_tiktok_item SET Status = @inStatus WHERE TMDTItemId = @inItemId", conn))
                {
                    cmd.CommandType = CommandType.Text;
                    cmd.Parameters.AddWithValue("@inStatus", commonItem.bActive ? 0 : 1);
                    cmd.Parameters.AddWithValue("@inItemId", commonItem.itemId);
                    await cmd.ExecuteNonQueryAsync();
                }
            }
            catch (Exception ex)
            {
                MyLogger.GetInstance().Warn(ex.ToString());
            }
        }

        public static async Task TikTokUpdateStatusOfModelToDbConnectOutAsync(
            List<CommonModel> commonModelList,
            MySqlConnection conn)
        {
            try
            {
                using (MySqlCommand cmd = new MySqlCommand(
                    @"UPDATE tb_tiktok_model SET Status = @inStatus WHERE TMDTModelId = @inModelId", conn))
                {
                    cmd.CommandType = CommandType.Text;
                    cmd.Parameters.AddWithValue("@inStatus", 0);
                    cmd.Parameters.AddWithValue("@inModelId", 0L);
                    foreach (var commonModel in commonModelList)
                    {
                        cmd.Parameters[0].Value = commonModel.bActive ? 0 : 1;
                        cmd.Parameters[1].Value = commonModel.modelId;
                        await cmd.ExecuteNonQueryAsync();
                    }
                }
            }
            catch (Exception ex)
            {
                MyLogger.GetInstance().Warn(ex.ToString());
            }
        }

        // Lấy được danh sách TikTokModelId, TMDTTikTokModelId
        private static async Task<List<Tuple<int, long>>> ListModelOfItemAsync(long tMDTItemId,
            MySqlConnection conn)
        {
            List<Tuple<int, long>> lsModel = new List<Tuple<int, long>>();
            try
            {
                using (MySqlCommand cmd = new MySqlCommand("st_tbTikTokItem_Get_Model_From_TMDTItemId", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@inTMDTItemId", tMDTItemId);

                    using (MySqlDataReader rdr = (MySqlDataReader)await cmd.ExecuteReaderAsync())
                    {
                        while (await rdr.ReadAsync())
                        {
                            lsModel.Add(Tuple.Create(MyMySql.GetInt32(rdr, "ModelId"),
                                MyMySql.GetInt64(rdr, "TMDTModelId")));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MyLogger.GetInstance().Warn(ex.ToString());
            }

            return lsModel;
        }

        // Check item, model đã được lưu vào bảng tương ứng item, model
        // Nếu chưa lưu ta thực hiện lưu
        // Nếu đã lưu model trong db nhưng không còn tồn tại trên sàn TMDT ta xóa trong db
        // Ta chỉ check được với model khi chọn xem item, check item đã bị xóa trên db
        // không thực hiện ở đây
        // Trả về true nếu item đã tồn tại và không thêm mới model nào,
        // ngược lại trả về false
        public static async Task<Boolean> TikTokInsertIfDontExistConnectOutAsync(CommonItem item,
            MySqlConnection conn)
        {
            Boolean exist = false;
            try
            {
                long itemIdInserted = 0;
                // Kiểm tra itemId đã tồn tại trong bảng tbTikTokitem
                using (MySqlCommand cmd = new MySqlCommand(
                    @"SELECT * FROM webplaywithme.tb_tiktok_item WHERE TMDTItemId = @inTMDTItemId",
                    conn))
                {
                    cmd.CommandType = CommandType.Text;
                    cmd.Parameters.AddWithValue("@inTMDTItemId", item.itemId);

                    using (MySqlDataReader rdr = (MySqlDataReader)await cmd.ExecuteReaderAsync())
                    {
                        while (await rdr.ReadAsync())
                        {
                            itemIdInserted = MyMySql.GetInt64(rdr, "Id");
                            exist = true;
                        }
                    }
                }
                // Lưu item, model vào db lần đầu
                if (!exist)
                {
                    itemIdInserted = await InserttbTikTokItemAsync(item, conn);

                    int length = item.models.Count;
                    for (int i = 0; i < length; i++)
                    {
                        await InserttbTikTokModelAsync(itemIdInserted, item.models[i], conn);
                    }
                }
                else // Model trên sàn nào chưa lưu ta lưu vào db, model nào đã xóa trên sàn ta xóa trên db
                {
                    MyLogger.GetInstance().Warn("TikTok Start xử lý model trên sàn có thay đổi so với model lưu trên db");

                    // Cập nhật trạng thái item vào DB
                    await TikTokUpdateStatusOfItemToDbConnectOutAsync(item, conn);

                    // Lấy list TikTok model id đã lưu trong db
                    List<Tuple<int, long>> lsTupleTMDTModelOnDb = await ListModelOfItemAsync(item.itemId, conn);

                    // Danh sách model đã bị xóa trên sàn
                    List<int> lsTMDTTikTokModelNeedDeleteOnDb = new List<int>();
                    Boolean existTemp = false;
                    foreach (var id in lsTupleTMDTModelOnDb)
                    {
                        existTemp = false;
                        foreach (var m in item.models)
                        {
                            if (id.Item2 == m.modelId)
                            {
                                existTemp = true;
                                break;
                            }
                        }
                        if (!existTemp)
                        {
                            lsTMDTTikTokModelNeedDeleteOnDb.Add(id.Item1);
                        }
                    }
                    if (lsTMDTTikTokModelNeedDeleteOnDb.Count > 0)
                    {
                        //// Xóa trên tbTikTokmapping, tbpwmmappingother, tbTikTokmodel
                        //using (MySqlCommand cmdTem = new MySqlCommand("st_tbTikTokModel_Delete_From_Id", conn))
                        using (MySqlCommand cmdTem = new MySqlCommand("UPDATE `tb_tiktok_model` SET `Status` = 1 WHERE `tb_tiktok_model`.`Id` = @inModelId;", conn))
                        {
                            cmdTem.CommandType = CommandType.Text;
                            cmdTem.Parameters.AddWithValue("@inModelId", 0);
                            foreach (var id in lsTMDTTikTokModelNeedDeleteOnDb)
                            {
                                cmdTem.Parameters[0].Value = id;
                                await cmdTem.ExecuteNonQueryAsync();
                            }
                        }
                    }

                    // Danh sách model có trên sàn nhưng không có trên db
                    List<CommonModel> lsTMDTModelNeedSaveOnDb = new List<CommonModel>();
                    List<CommonModel> lsTMDTModelExistOnDb = new List<CommonModel>();
                    foreach (var m in item.models)
                    {
                        existTemp = false;
                        foreach (var id in lsTupleTMDTModelOnDb)
                        {
                            if (id.Item2 == m.modelId)
                            {
                                existTemp = true;
                                break;
                            }
                        }
                        if (!existTemp)
                        {
                            lsTMDTModelNeedSaveOnDb.Add(m);
                        }
                        else
                        {
                            lsTMDTModelExistOnDb.Add(m);
                        }
                    }
                    // Cập nhật trạng thái của model nếu đã tồn tại
                    if (lsTMDTModelExistOnDb.Count > 0)
                    {
                        await TikTokUpdateStatusOfModelToDbConnectOutAsync(lsTMDTModelExistOnDb, conn);
                    }

                    // Thêm model mới vào tbTikTokmodel
                    if (lsTMDTModelNeedSaveOnDb.Count > 0)
                    {
                        exist = false;
                        foreach (var m in lsTMDTModelNeedSaveOnDb)
                        {
                            await InserttbTikTokModelAsync(itemIdInserted, m, conn);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MyLogger.GetInstance().Warn(ex.ToString());
            }

            return exist;
        }

        private static async Task TikTokReadMappingAsync(CommonItem item, MySqlDataReader rdr)
        {
            long modelIdTemp;
            while (await rdr.ReadAsync())
            {
                modelIdTemp = MyMySql.GetInt64(rdr, "TMDTModelId");

                // Lấy dữ liệu về mapping
                if (MyMySql.GetInt32(rdr, "MappingId") != -1)
                {
                    Mapping map = new Mapping();
                    map.quantity = MyMySql.GetInt32(rdr, "MappingQuantity");

                    Product product = new Product();
                    product.id = MyMySql.GetInt32(rdr, "ProductId");
                    product.name = MyMySql.GetString(rdr, "ProductName");
                    product.quantity = MyMySql.GetInt32(rdr, "ProductQuantity");
                    product.bookCoverPrice = MyMySql.GetInt32(rdr, "BookCoverPrice");
                    product.discount = MyMySql.GetFloat(rdr, "Discount");
                    product.publisherId = MyMySql.GetInt32(rdr, "PublisherId");
                    product.SetFirstSrcImage();
                    map.product = product;

                    // Tìm model object
                    foreach (var model in item.models)
                    {
                        if (model.modelId == modelIdTemp)
                        {
                            model.mapping.Add(map);
                            break;
                        }
                    }
                }
            }
        }

        public static async Task TikTokGetListCommonItemFromListItemConnectOutAsync(
            List<CommonItem> lsCommonItem,
            MySqlConnection conn)
        {
            try
            {
                using (MySqlCommand cmd = new MySqlCommand("st_tbTikTokItem_Get_All_From_TMDTItem_Id", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@inTMDTItemId", long.MaxValue);
                    foreach (var item in lsCommonItem)
                    {
                        cmd.Parameters[0].Value = item.itemId;
                        using (MySqlDataReader rdr = (MySqlDataReader)await cmd.ExecuteReaderAsync())
                        {
                            await TikTokReadMappingAsync(item, rdr);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MyLogger.GetInstance().Warn(ex.ToString());
            }
        }

        public static void TikTokReadCommonItem(List<CommonItem> list, MySqlDataReader rdr)
        {
            CommonItem commonItem = null;
            CommonModel commonModel = null;
            int dbItemId = MyMySql.GetInt32(rdr, "ItemId");
            int dbModelId = MyMySql.GetInt32(rdr, "ModelId");
            if (list.Count() == 0)
            {
                commonItem = new CommonItem(Common.eTikTok);
                list.Add(commonItem);
            }
            else
            {
                // Đọc sang item mới vì kết quả sql đã được order by theo itemid, modelid
                if (list[list.Count() - 1].dbItemId != dbItemId)
                {
                    commonItem = new CommonItem(Common.eTikTok);
                    list.Add(commonItem);
                }
            }
            if (commonItem != null)
            {
                commonItem.dbItemId = dbItemId;
                commonItem.itemId = MyMySql.GetInt64(rdr, "TMDTItemId");
                commonItem.name = MyMySql.GetString(rdr, "ItemName");
                commonItem.imageSrc = MyMySql.GetString(rdr, "ItemImage");

                int status = MyMySql.GetInt32(rdr, "ItemStatus");
                if (status == 0)
                    commonItem.bActive = true;
                else
                    commonItem.bActive = false;
            }
            else
            {
                commonItem = list[list.Count() - 1];
            }

            if (commonItem.models.Count() == 0)
            {
                commonModel = new CommonModel();
                commonItem.models.Add(commonModel);
            }
            else
            {
                // Đọc sang model mới vì kết quả sql đã được order by theo itemid, modelid
                if (commonItem.models[commonItem.models.Count() - 1].dbModelId != dbModelId)
                {
                    commonModel = new CommonModel();
                    commonItem.models.Add(commonModel);
                }
            }
            if (commonModel != null)
            {
                commonModel.dbModelId = dbModelId;
                commonModel.modelId = MyMySql.GetInt64(rdr, "TMDTModelId");
                commonModel.name = MyMySql.GetString(rdr, "ModelName");
                commonModel.imageSrc = MyMySql.GetString(rdr, "ModelImage");
                int status = MyMySql.GetInt32(rdr, "ModelStatus");
                if (status == 0)
                    commonModel.bActive = true;
                else
                    commonModel.bActive = false;
            }
            else
            {
                commonModel = commonItem.models[commonItem.models.Count() - 1];
            }
            // Thêm mapping
            Mapping mapping = new Mapping();
            mapping.quantity = MyMySql.GetInt32(rdr, "MappingQuantity");

            Product product = new Product();
            product.id = MyMySql.GetInt32(rdr, "ProductId");
            product.name = MyMySql.GetString(rdr, "ProductName");
            product.status = MyMySql.GetInt32(rdr, "ProductStatus");
            product.quantity = MyMySql.GetInt32(rdr, "ProductQuantity");
            product.bookCoverPrice = MyMySql.GetInt32(rdr, "BookCoverPrice");
            product.discount = MyMySql.GetFloat(rdr, "Discount");
            product.publisherId = MyMySql.GetInt32(rdr, "PublisherId");
            mapping.product = product;

            commonModel.mapping.Add(mapping);
        }

        // Từ bảng tbNeedUpdateQuantity lấy được danh sách sản phẩm TikTok có thay đổi số lượng
        // cần cập nhật
        public static async Task<List<CommonItem>> TikTokGetListNeedUpdateQuantityConnectOutAsync(MySqlConnection conn)
        {
            List<CommonItem> listCI = new List<CommonItem>();
            try
            {
                using (MySqlCommand cmd = new MySqlCommand("st_tbTikTokItem_Get_Need_Update_Quantity", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    using (MySqlDataReader rdr = (MySqlDataReader)await cmd.ExecuteReaderAsync())
                    {
                        while (await rdr.ReadAsync())
                        {
                            TikTokReadCommonItem(listCI, rdr);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MyLogger.GetInstance().Warn(ex.ToString());
            }
            return listCI;
        }

        public static async Task<List<CommonItem>> TikTokGetListMappingOfProductAsync(int productId, MySqlConnection conn)
        {
            List<CommonItem> listCI = new List<CommonItem>();
            try
            {
                using (MySqlCommand cmd = new MySqlCommand("st_tbTikTokItem_Get_From_Mapping_Product_Id", conn))
                {
                    cmd.Parameters.AddWithValue("@inProductId", productId);
                    cmd.CommandType = CommandType.StoredProcedure;
                    using (MySqlDataReader rdr = (MySqlDataReader)await cmd.ExecuteReaderAsync())
                    {
                        while (await rdr.ReadAsync())
                        {
                            TikTokReadCommonItem(listCI, rdr);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MyLogger.GetInstance().Warn(ex.ToString());
                listCI.Clear();
            }
            return listCI;
        }

        // Lấy được Item mapping với sản phẩm trong kho thuộc 1 combo
        public static async Task<List<CommonItem>> TikTokGetListMappingOfComboAsync(int comboId,
            MySqlConnection conn)
        {
            List<CommonItem> listCI = new List<CommonItem>();
            try
            {
                using (MySqlCommand cmd = new MySqlCommand("st_tbTikTokItem_Get_From_Mapping_Combo_Id", conn))
                {
                    cmd.Parameters.AddWithValue("@inComboId", comboId);
                    cmd.CommandType = CommandType.StoredProcedure;
                    using (MySqlDataReader rdr = (MySqlDataReader)await cmd.ExecuteReaderAsync())
                    {
                        while (await rdr.ReadAsync())
                        {
                            TikTokReadCommonItem(listCI, rdr);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MyLogger.GetInstance().Warn(ex.ToString());
                listCI.Clear();
            }
            return listCI;
        }

        // Lấy được thông tin chi tiết
        public static async Task TikTokGetItemFromIdConnectOutAsync(long id,
            CommonItem item,
            MySqlConnection conn)
        {
            try
            {
                using (MySqlCommand cmd = new MySqlCommand("st_tbTikTokItem_Get_All_From_TMDTItem_Id", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@inTMDTItemId", id);
                    using (MySqlDataReader rdr = (MySqlDataReader)await cmd.ExecuteReaderAsync())
                    {
                        await TikTokReadMappingAsync(item, rdr);
                    }
                }
            }
            catch (Exception ex)
            {
                MyLogger.GetInstance().Warn(ex.ToString());
            }
        }

        public static async Task<MySqlResultState> TikTokUpdateMappingAsync(List<CommonForMapping> ls)
        {
            MySqlResultState result = new MySqlResultState();

            int length = ls.Count;
            try
            {
                using (MySqlConnection conn = new MySqlConnection(MyMySql.connStr))
                {
                    await conn.OpenAsync();

                    using (MySqlCommand cmd = new MySqlCommand("st_tbTikTokModel_Get_From_ItemId_ModelId", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@inItemId", Int64.MaxValue);
                        cmd.Parameters.AddWithValue("@inModelId", Int64.MaxValue);

                        for (int i = 0; i < length; i++)
                        {
                            cmd.Parameters[0].Value = ls[i].itemId;
                            cmd.Parameters[1].Value = ls[i].modelId;
                            using (MySqlDataReader rdr = (MySqlDataReader)await cmd.ExecuteReaderAsync())
                            {
                                while (await rdr.ReadAsync())
                                {
                                    ls[i].dbModelId = MyMySql.GetInt32(rdr, "ModelId");
                                }
                            }
                        }
                    }

                    // Xóa mapping cũ
                    using (MySqlCommand cmd = new MySqlCommand(
                        @"DELETE FROM `tb_tiktok_mapping` WHERE `ModelId` = @inModelId;",
                        conn))
                    {
                        cmd.CommandType = CommandType.Text;
                        cmd.Parameters.AddWithValue("@inModelId", 0);
                        for (int i = 0; i < length; i++)
                        {
                            cmd.Parameters[0].Value = ls[i].dbModelId;
                            await cmd.ExecuteNonQueryAsync();
                        }
                    }

                    // Insert mapping mới
                    using (MySqlCommand cmd = new MySqlCommand("st_tbTikTokMapping_Insert", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@inModelId", 0);
                        cmd.Parameters.AddWithValue("@inProductId", 0);
                        cmd.Parameters.AddWithValue("@inProductQuantity", 0);
                        for (int i = 0; i < length; i++)
                        {
                            if (ls[i].dbModelId > 0)
                            {
                                cmd.Parameters[0].Value = ls[i].dbModelId;
                                for (int j = 0; j < ls[i].lsProductId.Count; j++)
                                {
                                    cmd.Parameters[1].Value = ls[i].lsProductId[j];
                                    cmd.Parameters[2].Value = ls[i].lsProductQuantity[j];
                                    await cmd.ExecuteNonQueryAsync();
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MyLogger.GetInstance().Warn(ex.ToString());
            }
            return result;
        }

        public static async Task<List<CommonItem>> TikTokGetItemOnDBAsync(MySqlConnection conn)
        {
            List<CommonItem> lsCommonItem = new List<CommonItem>();
            try
            {
                using (MySqlCommand cmd = new MySqlCommand("st_tbTikTokItem_Get_Item_Model_All", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    using (MySqlDataReader rdr = (MySqlDataReader)await cmd.ExecuteReaderAsync())
                    {
                        while (await rdr.ReadAsync())
                        {
                            TikTokReadCommonItem(lsCommonItem, rdr);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MyLogger.GetInstance().Warn(ex.ToString());
                lsCommonItem = null;
            }
            return lsCommonItem;
        }

        // Lấy mapping của sản phẩm trong đơn hàng
        public static async Task TikTokGetMappingOfCommonOrderConnectOutAsync(CommonOrder commonOrder, MySqlConnection conn)
        {
            try
            {
                using (MySqlCommand cmd = new MySqlCommand("st_tbTikTokMapping_Get_From_Item_ModelId", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@inTMDTItemId", long.MinValue);
                    cmd.Parameters.AddWithValue("@inTMDTModelId", long.MinValue);

                    int quantity = 0;
                    Product pro = null;
                    for (int i = 0; i < commonOrder.listItemId.Count; i++)
                    {
                        cmd.Parameters[0].Value = commonOrder.listItemId[i];
                        if (commonOrder.listModelId[i] == 0)
                            cmd.Parameters[1].Value = -1;
                        else
                            cmd.Parameters[1].Value = commonOrder.listModelId[i];

                        commonOrder.listMapping.Add(new List<Mapping>());

                        using (MySqlDataReader rdr = (MySqlDataReader)await cmd.ExecuteReaderAsync())
                        {
                            while (await rdr.ReadAsync())
                            {
                                // Đã được mapping
                                if (MyMySql.GetInt32(rdr, "ProductId") != -1)
                                {
                                    quantity = MyMySql.GetInt32(rdr, "Quantity");
                                    pro = new Product();
                                    pro.id = MyMySql.GetInt32(rdr, "ProductId");
                                    pro.code = MyMySql.GetString(rdr, "ProductCode");
                                    pro.barcode = MyMySql.GetString(rdr, "ProductBarcode");
                                    pro.name = MyMySql.GetString(rdr, "ProductName");
                                    pro.quantity = MyMySql.GetInt32(rdr, "ProductQuantity");
                                    pro.positionInWarehouse = MyMySql.GetString(rdr, "ProductPositionInWarehouse");
                                    pro.SetFirstSrcImage();
                                    commonOrder.listMapping[i].Add(new Mapping(pro, quantity));
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MyLogger.GetInstance().Warn(ex.ToString());
            }
        }
    }
}
