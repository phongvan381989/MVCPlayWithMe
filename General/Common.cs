using ImageMagick;
using MediaToolkit;
using MediaToolkit.Model;
using MediaToolkit.Options;
using MVCPlayWithMe.Models;
using MVCPlayWithMe.Models.BankAccount;
using MVCPlayWithMe.Models.SanPhamModel;
using MySqlConnector;
using Newtonsoft.Json;
using RestSharp;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace MVCPlayWithMe.General
{
    public class Common
    {
        public static readonly List<string> ImageExtensions = new List<string> { ".jpg", ".jpeg", ".jfif", ".png", ".svg",".webp"};
        public static readonly List<string> VideoExtensions = new List<string> { ".mp4" };
        public static readonly string webpExtension = ".webp";
        public static readonly string dateFormat = "yyyy-MM-dd";
        public static readonly int quota = 5;
        public static readonly string srcNoImageThumbnail = "/Media/NoImageThumbnail.png";
        public static readonly int offset = 20;
        public static readonly int rowOnPage = 6; // Số dòng item trên trang kết quả tìm kiếm
        public static readonly string httpsVoiBeNho = "https://voibenho.com";
        public static readonly string titleVoiBeNho = "Tiệm sách Voi bé nhỏ";
        public static readonly string idFacebookPageTiemSachVBN = "977121205479172";

        public static readonly string messageRetryLater = "Vui lòng thử lại sau.";

        public static Int16 orderDeadline = 48; // 48 h sau khi đặt hàng mà khách chưa thanh toán thì đơn sẽ bị hủy 

        // dùng cho url
        public static readonly string urlSeperator = @"/";
        // dùng cho đường dẫn window
        public static readonly string pathSeperator = @"\";

        public static readonly string tail320 = "_320";
        public static readonly JsonSerializerSettings jsonSerializersettings = new JsonSerializerSettings
        {
            NullValueHandling = NullValueHandling.Ignore,
            MissingMemberHandling = MissingMemberHandling.Ignore
        };

        public static readonly int minPrice = 25000;

        // Từ thực tế thấy:
        // set deal giảm giá khi tồn kho >= 3, khi tồn kho < 3 deal của tiki bị tắt
        // Nếu sản phẩm có tồn kho < 3, ta set deal mới thì không bị tắt
        public static readonly int minQuantityOfDealTiki = 2;

        public static readonly RestClient client = new RestClient();

        private static BankAccount bankAccount;

        // Cookie const
        #region Cookie
        // Giá trị là UserCookieIdentify, phục vụ check khách hàng đăng nhập
        public static readonly string userIdKey = "uid";
        // Chỉ có cookie này khi đăng nhập như người quản trị.
        // Giá trị là AdministratorCookieIdentify, phục vụ check admin đăng nhập
        public static readonly string visitorType = "visitorType";
        // cookie có dạng: cart=id=123#q=10#real=1$id=321#q=1#real=0$....$id=321#q=2#real=0
        // id: mã model, q: số lượng thêm vào giỏ hàng, real: 1-thực sự chọn mua, 0-có thể mua sau này
        public static readonly string cartKey = "cart";

        public static readonly string customerInforKey = "cusinfor";
        public static readonly string orderIdList = "orderList"; // danh sách mã đơn hàng đối với khách vãng lai
        public static readonly int standardShipFeeInHaNoi = 15000; // Phí ship tiêu chuẩn trong Hà Nội
        public static readonly int standardShipFeeOutHaNoi = 25000; // Phí ship tiêu chuẩn ngoài Hà Nội
        #endregion

        public enum EECommerceType
        {
            PLAY_WITH_ME,
            TIKI,
            SHOPEE,
            LAZADA,
            TIKTOK,
            MANUAL,
            ALL
        }

        // Trả về kiểu Enum
        public static EECommerceType GetEECommerceTypeFromString(string eType)
        {
            EECommerceType eEnumType = EECommerceType.ALL;
            if(eType == ePlayWithMe)
            {
                eEnumType = EECommerceType.PLAY_WITH_ME;
            }
            else if (eType == eTiki)
            {
                eEnumType = EECommerceType.TIKI;
            }
            else if (eType == eShopee)
            {
                eEnumType = EECommerceType.SHOPEE;
            }
            else if (eType == eLazada)
            {
                eEnumType = EECommerceType.LAZADA;
            }
            else if(eType == eManual)
            {
                eEnumType = EECommerceType.MANUAL;
            }
            else if(eType == eTikTok)
            {
                eEnumType = EECommerceType.TIKTOK;
            }
            return eEnumType;
        }

        public static string GetStringFromEECommerceType(EECommerceType eEnumType)
        {
            string stringType = eAll;
            if(eEnumType == EECommerceType.PLAY_WITH_ME)
            {
                stringType = ePlayWithMe;
            }
            else if(eEnumType == EECommerceType.TIKI)
            {
                stringType = eTiki;
            }
            else if (eEnumType == EECommerceType.SHOPEE)
            {
                stringType = eShopee;
            }
            else if (eEnumType == EECommerceType.LAZADA)
            {
                stringType = eLazada;
            }
            return stringType;
        }

        public enum ECommerceOrderStatus
        {
            PACKED, // Đơn thực tế được đóng
            RETURNED,// Đơn thực tế hoàn về kho
            BOOKED, // Đã trừ số lượng trong kho theo đơn phát sinh trên sàn, nhưng chưa PACKED
            UNBOOKED,// Đã cộng số lượng trong kho khi đơn trên sàn hủy và trạng thái là BOOKED
            DONT_EXIST// Chưa tồn tại trong DB
        }

        public static string eShopee = "SHOPEE";
        public static string eTiki = "TIKI";
        public static string eLazada = "LAZADA";
        public static string ePlayWithMe = "PLAYWITHME";
        public static string eTikTok = "TIKTOK";
        public static string eManual = "MANUAL";
        public static string eAll = "ALL";

        public static string tikiActive = "ACTIVE";
        public static string tikiUnactive = "UNACTIVE";

        public static string tikiPWMHome = "https://tiki.vn/cua-hang/play-with-me";

        #region Tiki Deal Discount
        // Thời gian bắt đầu mặc định là thời điểm hiện tại + 10 phút
        // Khoảng thời gian mặc định là 180 ngày
        // qty_max, qty_limit không giới hạn mặc định là 10000
        public static int qtyMaxTikiDealDiscount = 10000;
        public static int qtyLimitTikiDealDiscount = 10000;
        public static int intervalTikiDealDiscount = 180; // 180 ngày
        public static int minutesAddNowTikiDealDiscount = 10; // 10 phút
        public static int maxOfCreatingRequestBodyObject = 100;// Khi tạo deal, số sku tối đa
        #endregion

        public static string[] OrderStatusArray = { "Đã Đóng", "Đã Hoàn", "Giữ Chỗ", "Hủy Giữ Chỗ", "Chưa Tồn Tại" };
        //public static string returnedOrder = "Đã Hoàn";
        //public static string packedOrder = "Đã Đóng";
        //public static string bookedOrder = "Giữ Chỗ";
        //public static string unbookedOrder = "Hủy Giữ Chỗ";

        /// <summary>
        /// Đường dẫn thư mục chứa file ảnh
        /// </summary>
        public static string ProductMediaFolderPath;
        public static string absoluteProductMediaFolderPath;

        public static string ItemMediaFolderPath;
        public static string absoluteItemMediaFolderPath;

        public static string SanPhamMediaFolderPath;
        public static string absoluteSanPhamMediaFolderPath;

        public static string ComboMediaFolderPath;
        public static string absoluteComboMediaFolderPath;

        public static string MediaFolderPath;
        public static string TemporaryImageShopeeMediaFolderPath;
        public static string TemporaryImageTikiMediaFolderPath;
        public static string absoluteForCreateMediaFolderPath;

        public static string srcCertificateFolderPath;

        public static async Task<BankAccount> GetBankAccountAsync()
        {
            if (bankAccount == null)
            {
                bankAccount = await BankAccountMySql.GetActiveBankAccountAsync();
            }
            return bankAccount;
        }

        /// <summary>
        /// Lấy được đường dẫn tuyệt đối thư mục chứa media của sản phẩm hoặc trả về null nếu không có.
        /// </summary>
        /// <returns></returns>
        public static string GetAbsoluteProductMediaFolderPath(string productId)
        {
            string path = absoluteProductMediaFolderPath + productId + urlSeperator;
            //MyLogger.GetInstance().Info(path);
            if (!Directory.Exists(path))
            {
                //Directory.CreateDirectory(path);
                path = null;
            }
            return path;
        }

        /// <summary>
        /// Lấy được đường dẫn Src thư mục chứa certificate của sàn, nhà phát hành.
        /// eType: TIKI, SHOPEE, LAZADA,..
        /// </summary>
        /// <returns></returns>
        public static string GetSrcCertificateFolderPath(string eType)
        {
            string path = string.Empty;
            if (eType == eTiki)
            {
                path = srcCertificateFolderPath + eTiki + urlSeperator;
            }
            else if (eType == eShopee)
            {
                path = srcCertificateFolderPath + eShopee + urlSeperator;
            }
            else if (eType == eLazada)
            {
                path = srcCertificateFolderPath + eLazada + urlSeperator;
            }
            return path;
        }

        public static string CreateAbsoluteProductMediaFolderPath(string productId)
        {
            string path = absoluteProductMediaFolderPath + productId + urlSeperator;
            Directory.CreateDirectory(path);
            // Tạo thư mục 320
            Directory.CreateDirectory(absoluteProductMediaFolderPath + productId + tail320);
            return path;
        }

        /// <summary>
        /// Lấy đường dẫn tuyệt đối thư mục chứa media của sản phẩm (tb_san_pham) hoặc null nếu không có
        /// </summary>
        public static string GetAbsoluteSanPhamMediaFolderPath(string sanPhamId)
        {
            string path = absoluteSanPhamMediaFolderPath + sanPhamId + urlSeperator;
            if (!Directory.Exists(path))
            {
                path = null;
            }
            return path;
        }

        /// <summary>
        /// Lấy đường dẫn tuyệt đối thư mục chứa media thumbnail của sản phẩm (tb_san_pham) hoặc null nếu không có
        /// </summary>
        public static string GetAbsoluteThumbnailSanPhamMediaFolderPath(string sanPhamId)
        {
            string path = absoluteSanPhamMediaFolderPath + sanPhamId + Common.tail320 + urlSeperator;
            if (!Directory.Exists(path))
            {
                path = null;
            }
            return path;
        }

        /// <summary>
        /// Tạo thư mục media cho sản phẩm  gồm cả thư mục 320(tb_san_pham)
        /// </summary>
        public static string CreateAbsoluteSanPhamMediaFolderPath(string sanPhamId)
        {
            string path = absoluteSanPhamMediaFolderPath + sanPhamId + urlSeperator;
            Directory.CreateDirectory(path);
            // Tạo thư mục 320
            Directory.CreateDirectory(absoluteSanPhamMediaFolderPath + sanPhamId + tail320);
            return path;
        }

        // Lấy đường dẫn tuyệt đối tới file media của sản phẩm theo name, id sản phẩm (tb_san_pham)
        public static string GenerateAbsoluteSanPhamMediaUrl(string name, int id)
        {
            return $"{Common.httpsVoiBeNho}{Common.SanPhamMediaFolderPath}{id}/{name}";
        }

        // Lấy đường dẫn tương đối đến file media của sản phẩm theo name, id sản phẩm (tb_san_pham)
        public static string GenerateRelativeSanPhamMediaUrl(string name, int id)
        {
            return $"{Common.SanPhamMediaFolderPath}{id}/{name}";
        }

        // Lấy đường dẫn tương đối đến file media version 320 của sản phẩm theo name, id sản phẩm (tb_san_pham)
        public static string GenerateV320RelativeSanPhamMediaUrl(string name, int id)
        {
            return $"{Common.SanPhamMediaFolderPath}{id}{Common.tail320}/{name}";
        }

        // Helper: Tính kích thước 320px từ kích thước gốc mục đích giữ aspect ratio để set width, height cho thẻ img load="lazy"
        public static (uint width, uint height) Get320Dimensions(uint originalWidth, uint originalHeight)
        {
            if (originalWidth == 0 || originalHeight == 0)
                return (320, 480); // Fallback 2:3 ratio

            // Resize: width = 320, height scale theo tỷ lệ
            uint width = 320;
            uint height = (uint)Math.Round(originalHeight * (320.0 / originalWidth));

            return (width, height);
        }

        // Lấy đường dẫn tuyệt đối tới file ảnh fallback
        public static string GenerateAbsoluteNoImageUrl()
        {
            return $"{Common.httpsVoiBeNho}{Common.srcNoImageThumbnail}";
        }

        public static string GenerateAbsoluteFallbackImageUrl()
        {
            return $"{Common.httpsVoiBeNho}/Media/800_800LOGO.png";
        }

        ///// </summary>
        ///// <param name="productId"></param>
        ///// <summary>
        ///// Lấy tất cả file của sản phẩm
        ///// <returns></returns>
        //static private string[] GetAllAbsoluteFileNameOfProduct(string productId)
        //{
        //    string path = GetAbsoluteProductMediaFolderPath(productId);
        //    if (path == null)
        //        return new string[0] ;

        //    return Directory.GetFiles(path);
        //}

        // Không lấy file trong subfolder không sắp xếp tăng dần
        // mediaType: 0-lấy video và ảnh, 1-lấy ảnh, 2-lấy video
        public static void GetAllMediaFilesIncludeSubfolderDontSort(List<string> listMediaFiles, string folderPath, int mediaType)
        {
            listMediaFiles.Clear();

            // Check thư mục chứa tồn tại
            if (String.IsNullOrEmpty(folderPath))
                return;
            if (!Directory.Exists(folderPath))
                return;

            if (mediaType == 0 || mediaType == 1)
            {
                // Image formats
                foreach (string str in ImageExtensions)
                {
                    listMediaFiles.AddRange(Directory.GetFiles(folderPath, "*" + str, SearchOption.AllDirectories).ToList());
                }
            }
            if (mediaType == 0 || mediaType == 2)
            {
                foreach (string str in VideoExtensions)
                {
                    listMediaFiles.AddRange(Directory.GetFiles(folderPath, "*" + str, SearchOption.AllDirectories).ToList());
                }
            }
        }

        /// <summary>
        /// Từ id sản phẩm, lấy được đường dẫn tới ảnh dùng cho thẻ img
        /// </summary>
        /// <param name="productId"></param>
        /// <returns></returns>
        public static List<string> GetProductImageSrc(string productId)
        {
            List<string> src = new List<string>();

            string path = absoluteProductMediaFolderPath + productId + urlSeperator;
            if (!Directory.Exists(path))
            {
                return src;
            }

            string[] files = Directory.GetFiles(path);

            string relPath = ProductMediaFolderPath + productId + urlSeperator;

            foreach (var file in files)
            {
                if (ImageExtensions.Contains(Path.GetExtension(file).ToLower()))
                {
                    src.Add(relPath + Path.GetFileName(file));
                }
            }
            SortSourceFile(src);
            return src;
        }

        /// <summary>
        /// Từ id combo, lấy được đường dẫn tới ảnh dùng cho thẻ img
        /// </summary>
        /// <param name="comboId"></param>
        /// <returns></returns>
        public static List<string> GetComboImageSrc(string comboId)
        {
            List<string> src = new List<string>();

            string path = absoluteComboMediaFolderPath + comboId + urlSeperator;
            if (!Directory.Exists(path))
            {
                return src;
            }

            string[] files = Directory.GetFiles(path);

            string relPath = ComboMediaFolderPath + comboId + urlSeperator;

            foreach (var file in files)
            {
                if (ImageExtensions.Contains(Path.GetExtension(file).ToLower()))
                {
                    src.Add(relPath + Path.GetFileName(file));
                }
            }
            // Tên ảnh combo chưa được đặt theo thứ tự 0, 1,...
            //SortSourceFile(src);
            return src;
        }

        public static string GetAbsoluteComboMediaFolderPath(string comboId)
        {
            string path = absoluteComboMediaFolderPath + comboId + urlSeperator;
            if (!Directory.Exists(path))
            {
                path = null;
            }
            return path;
        }

        public static List<string> GetAbsoluteComboImage(string comboId)
        {
            List<string> src = new List<string>();

            string path = absoluteComboMediaFolderPath + comboId + urlSeperator;
            if (!Directory.Exists(path))
            {
                return src;
            }

            string[] files = Directory.GetFiles(path);

            return files.ToList();
        }

        //// Lấy ảnh đầu tiên của imageSrc cho nhanh
        //public static string GetFirstProductImageSrc(string productId)
        //{
        //    string path = System.Web.HttpContext.Current.Server.MapPath(ProductMediaFolderPath) + productId + Common.pathSeperator;
        //    //MyLogger.GetInstance().Info(path);
        //    if (!Directory.Exists(path))
        //    {
        //        return string.Empty;
        //    }

        //    string src = string.Empty;
        //    string[] files = Directory.GetFiles(path, "0.*");

        //    string relPath = ProductMediaFolderPath + productId + Common.pathSeperator;

        //    foreach (var file in files)
        //    {
        //        if (ImageExtensions.Contains(Path.GetExtension(file).ToLower()))
        //        {
        //            src = relPath + Path.GetFileName(file);
        //            break;
        //        }
        //    }
        //    return src;
        //}

        // Lấy ảnh đầu tiên của imageSrc cho nhanh
        public static string GetFirstProductImageSrc(string productId)
        {
            string src = string.Empty;
            try
            {
                string path = Common.absoluteProductMediaFolderPath + productId;
                if (Directory.Exists(path))
                {
                    // Tìm tất cả file có tên là "0" và phần mở rộng hợp lệ
                    string matchedFile = Directory
                        .EnumerateFiles(path)
                        .FirstOrDefault(f =>
                            Path.GetFileNameWithoutExtension(f).Equals("0", StringComparison.OrdinalIgnoreCase)
                            && ImageExtensions.Contains(Path.GetExtension(f).ToLower())
                        );

                    if (matchedFile != null)
                    {
                        src = ProductMediaFolderPath + productId + urlSeperator + Path.GetFileName(matchedFile);
                    }
                }
            }
            catch(Exception ex)
            {
                MyLogger.GetInstance().Warn(ex.Message);
                src = string.Empty;
            }
            return src;
        }

        /// <summary>
        /// Từ tên chuyển đổi sang số int
        /// </summary>
        /// <param name="fullFileName">Gồm đường dẫn</param>
        /// <returns></returns>
        private static int ConvertNameToInt(string fullFileName)
        {
            int intName = Common.ConvertStringToInt32(Path.GetFileNameWithoutExtension(fullFileName));
            return intName;
        }

        /// <summary>
        /// Sắp xếp tên file theo thứ tự tăng dần trực tiếp trên tham số
        /// </summary>
        /// <param name="src"> Mảng tên file gồm cả đường dẫn</param>
        /// <returns></returns>
        public static void SortSourceFile(List<string> src)
        {
            IDictionary<int, string> dicSrc = new Dictionary<int, string>();
            int indexTemp = 0;
            foreach(var file in src)
            {
                indexTemp = ConvertNameToInt(file);
                if(indexTemp < 0) // có lỗi khi đặt tên file
                {
                    return;
                }

                if (indexTemp != Int32.MinValue && !dicSrc.ContainsKey(indexTemp))
                {
                    dicSrc.Add(ConvertNameToInt(file), file);
                }
            }

            src.Clear();
            foreach (var k in dicSrc.OrderBy(x => x.Key))
            {
                src.Add(k.Value);
            }
        }

        /// <summary>
        /// Từ id sản phẩm, lấy ảnh đầu tiên (tên là 0.*) làm ảnh đại diện
        /// Nếu không có ảnh lấy ảnh mặc định
        /// </summary>
        /// <param name="productId"></param>
        /// <returns></returns>
        public static string GetThumbnailImageSrc(int productId)
        {
            string str = srcNoImageThumbnail;
            string path = GetAbsoluteProductMediaFolderPath(productId.ToString());
            string[] files = Directory.GetFiles(Path.GetDirectoryName(path), "0.*");

            string relPath = ProductMediaFolderPath + productId + urlSeperator;

            foreach (var file in files)
            {
                if (ImageExtensions.Contains(Path.GetExtension(file).ToLower()))
                {
                    str = relPath + Path.GetFileName(file);
                    break;
                }
            }
            return str;
        }

        /// <summary>
        ///  Từ list id sản phẩm, lấy list ảnh đầu tiên (tên là 0.*) làm ảnh đại diện
        /// </summary>
        /// <param name="lsProductId"></param>
        /// <returns></returns>
        public static List<string> GetListThumbnailImageSrc(List<int> lsProductId)
        {
            List<string> ls = new List<string>();
            if (lsProductId == null)
                return ls;

            foreach(var i in lsProductId)
            {
                ls.Add(GetThumbnailImageSrc(i));
            }
            return ls;
        }

        /// <summary>
        /// Từ id sản phẩm, lấy được đường dẫn tới video dùng cho thẻ video
        /// </summary>
        /// <param name="productId"></param>
        /// <returns></returns>
        public static List<string> GetProductVideoSrc(string productId)
        {
            List<string> src = new List<string>();

            string path = absoluteProductMediaFolderPath + productId + urlSeperator;
            if (!Directory.Exists(path))
            {
                return src;
            }

            string[] files = Directory.GetFiles(path);

            string relPath = ProductMediaFolderPath + productId + urlSeperator;

            foreach (var file in files)
            {
                if (VideoExtensions.Contains(Path.GetExtension(file).ToLower()))
                {
                    src.Add(relPath + Path.GetFileName(file));
                }
            }
            SortSourceFile(src);
            return src;
        }

        /// <summary>
        ///  Lấy được tên ảnh lớn nhất trong thư mục
        /// </summary>
        /// <param name="path"> đường dẫn</param>
        /// <returns>-1 nếu trong thư mục không chứa ảnh</returns>
        public static int GetMaxNameImage(string path)
        {
            int maxName = -1;
            string[] files = Directory.GetFiles(path);
            foreach(var file in files)
            {
                if (ImageExtensions.Contains(Path.GetExtension(file).ToLower()))
                {
                    int intName = ConvertNameToInt(file);
                    if (maxName < intName)
                        maxName = intName;
                }
            }
            //MyLogger.GetInstance().Info("maxName: " + maxName);
            return maxName;
        }

        /// <summary>
        ///  Lấy được tên ảnh lớn nhất trong thư mục
        /// </summary>
        /// <param name="path"> đường dẫn</param>
        /// <returns>-1 nếu trong thư mục không chứa video</returns>
        public static int GetMaxNameVideo(string path)
        {
            int maxName = -1;
            string[] files = Directory.GetFiles(path);
            foreach (var file in files)
            {
                if (VideoExtensions.Contains(Path.GetExtension(file).ToLower()))
                {
                    int intName  = ConvertNameToInt(file);
                    if (maxName < intName)
                        maxName = intName;
                }
            }
            //MyLogger.GetInstance().Info("maxName: " + maxName);
            return maxName;
        }

        /// <summary>
        /// VD: file ảnh gốc là: C:\Users\phong\OneDrive\Desktop\576\0.jfif.
        /// Ta tạo có check exist thư mục C:\Users\phong\OneDrive\Desktop\576_320 và lưu ảnh mới 0.jpg
        /// Ảnh mới có kính thước 320, chất lượng 100% ảnh gốc
        /// </summary>
        /// <param name="path"> Gồm cả tên file</param>
        /// <param name="isCreateFolder">Có tạo thư mục chứa phiên bản 320 không?</param>
        /// <returns></returns>
        public static string Get320PathFromOriginal(string path, bool isCreateFolder)
        {
            string newPath = string.Empty;

            // Lấy được foler ông
            string dir = Path.GetDirectoryName(path) + Common.tail320;
            if(isCreateFolder && !Directory.Exists(dir))
            {
                Directory.CreateDirectory(dir);
            }
            string x = Path.GetExtension(path);
            if (Path.GetExtension(path).ToLower() == ".png")
                newPath = dir + "\\" + Path.GetFileNameWithoutExtension(path) + ".png";
            else
                newPath = dir + "\\" + Path.GetFileNameWithoutExtension(path) + ".jpg";
            return newPath;
        }

        // Từ đường dẫn đến ảnh bình thường, xóa ảnh bình thường và ảnh nhỏ 320 
        public static void DeleteNormalAnd320Image(string path)
        {
            // Xóa ảnh gốc
            if (File.Exists(path))
            {
                System.IO.File.Delete(path);
            }

            // Xóa ảnh phiên bản 320
            string path320 = Get320PathFromOriginal(path, false);
            if (File.Exists(path320))
            {
                System.IO.File.Delete(path320);
            }
        }

        /// <summary>
        /// Xóa file ảnh hoặc video có tên không kể đuôi giống tên file trong tham số
        /// </summary>
        /// <param name="path">tên gồm đường dẫn</param>
        public static void DeleteImageVideoWithoutExtension(string path)
        {
            //MyLogger.GetInstance().Info(" Start DeleteImageVideoWithoutExtension: " + path);
            //// Check tên file là image hoặc video.
            Boolean isImage = ImageExtensions.Contains(Path.GetExtension(path).ToLower());

            // Lấy chỉ tên file
            string onlyName = Path.GetFileNameWithoutExtension(path);
            string directory = Path.GetDirectoryName(path);

            string[] files = Directory.GetFiles(directory, onlyName + ".*");//Nếu có mảng có 1 phần tử
            List<string> src = new List<string>();
            foreach (var f in files)
            {
                if (isImage)
                {
                    if (ImageExtensions.Contains(Path.GetExtension(f).ToLower()))
                    {
                        System.IO.File.Delete(f);
                        //MyLogger.GetInstance().Info("Delete: " + f);

                        // Xóa WebP tương ứng
                        string webpPath = Path.ChangeExtension(f, ".webp");
                        if (File.Exists(webpPath))
                        {
                            System.IO.File.Delete(webpPath);
                            //MyLogger.GetInstance().Info("Delete WebP: " + webpPath);
                        }

                        break;
                    }
                }
                else
                {
                    if (VideoExtensions.Contains(Path.GetExtension(f).ToLower()))
                    {
                        System.IO.File.Delete(f);
                        //MyLogger.GetInstance().Info("Delete: " + f);
                        break;
                    }
                }
            }

            // Xóa WebP thumbnail trong thư mục _320
            if (isImage)
            {
                try
                {
                    string parentDir = Directory.GetParent(directory).FullName;
                    string folderName = new DirectoryInfo(directory).Name;
                    string thumbFolder = Path.Combine(parentDir, folderName + Common.tail320);

                    if (Directory.Exists(thumbFolder))
                    {
                        string webpThumb = Path.Combine(thumbFolder, onlyName + ".webp");
                        if (File.Exists(webpThumb))
                        {
                            System.IO.File.Delete(webpThumb);
                            //MyLogger.GetInstance().Info("Delete WebP thumb: " + webpThumb);
                        }
                    }
                }
                catch
                {
                    // Ignore thumbnail deletion errors
                }
            }
        }

        /// <summary>
        ///  Xóa file có tên lớn hơn tên trong tham số.Ví dụ: tham số là :5.png xóa tất các ảnh 6.jpg, 7png,...
        /// </summary>
        /// <param name="path">tên gồm đường dẫn</param>
        public static void DeleteImageVideoNameGreat(string path)
        {
            Boolean isImage = ImageExtensions.Contains(Path.GetExtension(path).ToLower());
            int maxName = -1;
            if (isImage)
            {
                maxName = GetMaxNameImage(Path.GetDirectoryName(path));
            }
            else
            {
                maxName = GetMaxNameVideo(Path.GetDirectoryName(path));
            }
            int intName = ConvertNameToInt(path);
            if (intName != int.MinValue)
            {
                intName++;
                // Bắt đầu xóa file có tên lớn hơn intName
                while (intName <= maxName)
                {
                    string fileNameTemp = intName.ToString() + Path.GetExtension(path);
                    DeleteImageVideoWithoutExtension(Path.GetDirectoryName(path) + urlSeperator + fileNameTemp);
                    intName++;
                }
            }
        }

        // Xóa file trong thư mục, không xóa thư mục con
        // Xóa ảnh ở phiên bản _320
        // path: đường dẫn thư mục chứa ảnh normal
        public static void DeleteAllMediaFileInclude320(string path)
        {
            string[] files = Directory.GetFiles(path);

            foreach (var f in files)
            {
                System.IO.File.Delete(f);
            }

            // Xóa cả thư mục ảnh phiên bản 320
            string x = Path.GetDirectoryName(path) + Common.tail320;
            if (Directory.Exists(x))
            {
                Directory.Delete(x, true);
            }
            return;
        }


        // Xóa dữ liệu media ở Media\Item\itemId\Model
        public static void DeleteImageModelInclude320(int itemId, int modelId)
        {
            string path = Common.GetAbsoluteModelMediaFolderPath(itemId);
            if (path == null)
            {
                return;
            }

            string[] files = Directory.GetFiles(path, modelId.ToString() + ".*");
            foreach(var f in files)
            {
                System.IO.File.Delete(f);
            }

            // Xóa phiên bản 320
            // Vì path có "/" cuối cùng, ta xử lý cắt bỏ
            path = path + Common.tail320;
            path = Path.GetDirectoryName(path) + Common.tail320;
            if (Directory.Exists(path))
            {
                string[] files320 = Directory.GetFiles(path, modelId.ToString() + ".*");
                foreach (var f in files320)
                {
                    System.IO.File.Delete(f);
                }
            }
        }

        // Xóa dữ liệu media ở Media\Item\itemId
        public static void DeleteMediaItemInclude320(int itemId)
        {
            string path = Common.GetAbsoluteItemMediaFolderPath(itemId);
            if (path == null)
            {
                return;
            }
            if (!Directory.Exists(path))
                return;

            Directory.Delete(path,true);

            // Xóa phiên bản 320
            // Vì path có "/" cuối cùng, ta xử lý cắt bỏ
            path = Path.GetDirectoryName(path) + Common.tail320;
            if (Directory.Exists(path))
            {
                Directory.Delete(path, true);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="path">Folder chứa image/video</param>
        public static void DeleteAllImage(string path)
        {
            string[] files =  Directory.GetFiles(path);

            foreach (var f in files)
            {
                if (ImageExtensions.Contains(Path.GetExtension(f).ToLower()))
                {
                    System.IO.File.Delete(f);
                }
            }
            DeleteAllImage320(path);
        }

        // Xóa tất cả ảnh của thư mục 320 nếu có
        static public void DeleteAllImage320(string path)
        {
            // Không xóa thư mục, xóa file ảnh trong thư mục
            string x = Path.GetDirectoryName(path) + Common.tail320;
            string[] files = Directory.GetFiles(x);

            foreach (var f in files)
            {
                System.IO.File.Delete(f);
            }
        }

        public static void DeleteAllVideo(string path)
        {
            string[] files = Directory.GetFiles(path);

            foreach (var f in files)
            {
                if (VideoExtensions.Contains(Path.GetExtension(f).ToLower()))
                {
                    System.IO.File.Delete(f);
                }
            }
            return;
        }

        /// <summary>
        /// Xóa ảnh, video trong thư mục
        /// Xóa cả ảnh phiên bản 320
        /// </summary>
        /// <param name="path">Thư mục ảnh/video</param>
        /// <returns></returns>
        public static void DeleteMediaFolder(string path)
        {
            // Xóa thư mục ảnh/ video gốc
            if(!Directory.Exists(path))
            {
                return;
            }

            Directory.Delete(path, true);

            // Xóa cả thư mục ảnh phiên bản 320
            string x = Path.GetDirectoryName(path) + Common.tail320;
            if (Directory.Exists(x))
            {
                Directory.Delete(x, true);
            }
        }

        // Xóa file trong thư mục
        public static void DeleteFilesInDirectory(string directoryPath)
        {
            // Check if the directory exists
            if (Directory.Exists(directoryPath))
            {
                // Get all file paths in the directory
                string[] filePaths = Directory.GetFiles(directoryPath);

                // Iterate through each file and delete it
                foreach (string filePath in filePaths)
                {
                    try
                    {
                        File.Delete(filePath);
                        //System.Console.WriteLine($"Deleted file: {filePath}");
                    }
                    catch (IOException ex)
                    {
                        MyLogger.GetInstance().Warn($"Error deleting file {filePath}: {ex.Message}");
                    }
                }
            }
            else
            {
                MyLogger.GetInstance().Info($"Directory not found: {directoryPath}");
            }
        }

        public static Int32 ConvertStringToInt32(string str)
        {
            if(string.IsNullOrEmpty(str))
            {
                return System.Int32.MinValue;
            }

            int rs;
            try
            {
                rs = Int32.Parse(str);
            }
            catch (Exception ex)
            {
                MyLogger.GetInstance().Warn(str);
                MyLogger.GetInstance().Warn(ex.ToString());
                rs = System.Int32.MinValue;
            }

            return rs;
        }

        #region Xử lý ảnh lấy từ bên sàn thương mại điện tử
        /// <summary>
        ///  Từ url lấy được tên file
        /// </summary>
        /// <param name="url"https://salt.tikicdn.com/cache/280x280/ts/product/c5/53/ad/991011e797c67d6910b87491ddeee138.png </param>
        ///                  https://cf.shopee.vn/file/673f310b9b9152f0898752eb56e67ac6_tn
        /// <returns></returns>
        public static String GetNameFromURL(string url)
        {
            string fileName = string.Empty;
            if (string.IsNullOrEmpty(url))
                return fileName;

            // Lấy tên file ảnh
            // Từ url lấy được tên ảnh
            int lastIndex = url.LastIndexOf('/');
            if (lastIndex == -1 || lastIndex == url.Length - 1)
            {
            }
            else
            {
                fileName = url.Substring(lastIndex + 1);
            }
            if (!string.IsNullOrEmpty(fileName))
            {
                string extention = Path.GetExtension(fileName);
                if (string.IsNullOrEmpty(extention))
                    fileName = fileName + ".jfif";
            }
            return fileName;
        }

        /// <summary>
        /// Lấy được image source, nếu cần tải ảnh từ sàn TMDT
        /// </summary>
        /// <param name="url"></param>
        /// <param name="pathFolder"></param>
        public static string GetFullPathOfImage(string url, string pathFolder)
        {
            if (string.IsNullOrEmpty(url) || string.IsNullOrEmpty(pathFolder))
                return string.Empty;

            string fileName = GetNameFromURL(url);

            if (string.IsNullOrEmpty(fileName))
                return string.Empty;

            if (!File.Exists(Path.Combine(pathFolder, fileName)))
            {
                // Nếu ảnh chưa có ta download ảnh
                RestRequest request = new RestRequest(url, Method.GET);

                try
                {
                    var fileBytes = client.DownloadData(request);
                    File.WriteAllBytes(Path.Combine(pathFolder, fileName), fileBytes);
                }
                catch (Exception ex)
                {
                    MyLogger.GetInstance().Warn(ex.ToString());
                    return string.Empty;
                }
            }

            return Path.Combine(pathFolder, fileName);
        }

        /// <summary>
        /// Tên ảnh được lấy từ url
        /// Check xem ảnh đã tồn tại trong thư mục hay chưa? Nếu chưa tải ảnh từ địa chỉ web và lưu
        /// </summary>
        /// <param name="url">https://salt.tikicdn.com/cache/280x280/ts/product/c5/53/ad/991011e797c67d6910b87491ddeee138.png</param>
        ///                   https://cf.shopee.vn/file/673f310b9b9152f0898752eb56e67ac6_tn
        /// <param name="fileName">Tên gồm đường dẫn</param>
        public static int DownloadImageAndSaveWithName(string url, string fileName)
        {
            if (string.IsNullOrEmpty(url) || string.IsNullOrEmpty(fileName))
            {
                return 0;
            }

            // Check xem ảnh đã tồn tại hay chưa?
            if (File.Exists(fileName))
                return 0;

            //IRestResponse response = client.Execute(request);

            try
            {
                RestRequest request = new RestRequest(url, Method.GET);
                var fileBytes = client.DownloadData(request);
                File.WriteAllBytes(fileName, fileBytes);
            }
            catch (Exception ex)
            {
                MyLogger.GetInstance().Warn(ex.ToString());
                return -1;
            }
            return 1;
        }

        // <param name="fileName">Tên gồm đường dẫn</param>
        // Trả về đường dẫn đầy đủ của ảnh trên máy nếu thành công. Ngược lại empty
        public static async Task<string> DownloadVideo(string url, string filePath)
        {
            string path = string.Empty;
            if (string.IsNullOrEmpty(url) || string.IsNullOrEmpty(filePath))
            {
                return path;
            }

            string extention = Path.GetExtension(url);
            if (string.IsNullOrEmpty(extention))
            {
                extention = ".mp4";
                path = filePath + extention;
            }
            else
            {
                path = Path.ChangeExtension(filePath, extention);
            }

            // Check xem video đã tồn tại hay chưa?
            if (File.Exists(path))
                return path;

            //RestRequest request = new RestRequest(url, Method.GET);
            //IRestResponse response = client.Execute(request);

            //try
            //{
            //+    var fileBytes = client.DownloadDataAsync(request);
            //    File.WriteAllBytes(path, fileBytes);
            //}
            //catch (Exception ex)
            //{
            //    MyLogger.GetInstance().Warn(ex.ToString());
            //    return string.Empty;
            //}

            // Sử dụng try-catch để xử lý lỗi mạng, lỗi URL, hoặc lỗi truy cập tệp tin
            try
            {
                HttpClient _httpClient =  new HttpClient();
                // 1. Mở luồng dữ liệu từ URL BẤT ĐỒNG BỘ
                // Luồng của máy chủ được giải phóng trong khi chờ kết nối và dữ liệu bắt đầu về.
                using (var httpStream = await _httpClient.GetStreamAsync(url))
                {
                    // 2. Mở FileStream để ghi vào tệp tin cục bộ
                    // FileMode.Create: Tạo tệp mới hoặc ghi đè nếu đã tồn tại.
                    using (var fileStream = new FileStream(
                        path,
                        FileMode.Create,
                        FileAccess.Write,
                        FileShare.None,
                        bufferSize: 8192,
                        useAsync: true)) // useAsync=true là rất quan trọng cho I/O File Bất đồng bộ
                    {
                        // 3. Sao chép luồng dữ liệu BẤT ĐỒNG BỘ
                        // Lệnh này copy toàn bộ nội dung từ httpStream sang fileStream
                        // Nó tận dụng cơ chế I/O bất đồng bộ thực sự (True Async I/O) cho cả mạng và đĩa.
                        await httpStream.CopyToAsync(fileStream);
                    }
                }

                return path; // Tải thành công
            }
            catch (HttpRequestException ex)
            {
                // Xử lý lỗi liên quan đến HTTP (ví dụ: 404 Not Found, Timeout, Network Error)
                MyLogger.GetInstance().Warn($"Loi mang khi tai video: {ex.Message}");
                return string.Empty;
            }
            catch (IOException ex)
            {
                // Xử lý lỗi liên quan đến I/O tệp tin (ví dụ: không đủ quyền ghi)
                MyLogger.GetInstance().Warn($"Loi tep tin khi luu video: {ex.Message}");
                return string.Empty;
            }

            return path;
        }

        /// <summary>
        /// Tải ảnh từ url, add water mark và sinh phiên bản _320
        /// Tiki không cho dùng ảnh có logo khi đăng sản phẩm nên commnet chức năng thêm logo nên khi tải sản phẩm
        /// cho Product ta không add watermark
        /// </summary>
        /// <param name="url"></param>
        /// <param name="fileName"></param>
        /// <param name="isAddWatermark">isAddWatermark: true sinh watermark và xóa ảnh cũ, false thì không</param>
        public static void DownloadImageAddWaterMarkAndReduce(
            string url,
            string fileName,
            Boolean isAddWatermark)
        {
            if(string.IsNullOrEmpty(url) || string.IsNullOrEmpty(fileName))
            {
                return;
            }

            int rs = DownloadImageAndSaveWithName(url, fileName);
            if(rs == 1)
            {
                // Tiki không cho dùng ảnh có logo khi đăng sản phẩm nên commnet chức năng thêm logo
                if (isAddWatermark)
                {
                    // Thêm water mark
                    string newsaveToFileLoc = Common.AddWatermark_DeleteOriginalImageFunc(fileName);
                    // sinh phiên bản _320
                    ReduceImageSizeTo320AndSave(newsaveToFileLoc);
                }
                else
                {
                    ReduceImageSizeTo320AndSave(fileName);
                }
            }
        }

        // Đổi định dạng ảnh
        // Trả về đường dẫn đầy đủ của ảnh trên máy nếu thành công. Ngược lại empty
        public static string GenerateNewImageFormat_Core(
            string file,
            string newFormat, // ".png", ".jpg"
            Boolean isDelete)
        {
            string output = string.Empty;
            try
            {
                MyLogger.GetInstance().Info($"GenerateNewImageFormat_Core Dang xu ly file: {file}");

                // Đường dẫn đầu ra
                output = Path.ChangeExtension(file, newFormat);

                // Tải ảnh WebP
                // Đọc file WebP
                using (var image = new MagickImage(file))
                {
                    if (newFormat.ToUpper() == ".JPG")
                    {
                        image.Format = MagickFormat.Jpg; // Chuyển sang định dạng JPG
                        //image.Quality = 90; // Đặt chất lượng JPG (90%)
                        image.Quality = 85;
                    }
                    image.Write(output);
                }

                // Xóa ảnh cũ
                if (isDelete)
                {
                    File.Delete(file);
                }

                MyLogger.GetInstance().Info($"Da luu: {output}");
            }
            catch (Exception ex)
            {
                MyLogger.GetInstance().Info($"Loi khi xu ly file {file}: {ex.Message}");
                return string.Empty;
            }

            return output;
        }

        public static string GetImageFormat(byte[] imageData)
        {
            // Kiểm tra magic numbers
            if (imageData.Take(3).SequenceEqual(new byte[] { 0xFF, 0xD8, 0xFF }))
                return "jpg";
            if (imageData.Take(8).SequenceEqual(new byte[] { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A }))
                return "png";
            if (imageData.Take(4).SequenceEqual(new byte[] { 0x47, 0x49, 0x46, 0x38 }))
                return "gif";
            if (imageData.Take(4).SequenceEqual(new byte[] { 0x52, 0x49, 0x46, 0x46 }) &&
                imageData.Skip(8).Take(4).SequenceEqual(new byte[] { 0x57, 0x45, 0x42, 0x50 }))
                return "webp";
            if (imageData.Take(2).SequenceEqual(new byte[] { 0x42, 0x4D }))
                return "bmp";

            return "unknown"; // Không xác định được định dạng
        }

        // Tải ảnh từ url. Có đổi định dạng ảnh nếu cần
        // Trả về đường dẫn đầy đủ của ảnh trên máy nếu thành công. Ngược lại empty
        public static async System.Threading.Tasks.Task<string> DownloadImageFromImageSrc_CoreAsync(
            string saveDirectory,
            string imageSrc,
            string fileName)// Không gồm đường dẫn
        {
            string savePath = string.Empty;
            try
            {
                // Tải ảnh
                savePath = Path.Combine(saveDirectory, fileName); // Đường dẫn đầy đủ
                HttpClient _httpClient = new HttpClient();
                byte[] imageData = await _httpClient.GetByteArrayAsync(imageSrc);
                string imageFormat = GetImageFormat(imageData);

                if (imageFormat == "webp")
                {
                    string savePathTemp = Path.ChangeExtension(savePath, ".webp"); ; // Đường dẫn đầy đủ
                    File.WriteAllBytes(savePathTemp, imageData);
                    // Gọi hàm covert ảnh webp sang định dạng jpg/png
                    return GenerateNewImageFormat_Core(savePathTemp, Path.GetExtension(fileName), true);

                }
                else if (imageFormat == "gif")
                {
                    string savePathTemp = Path.ChangeExtension(savePath, ".gif"); ; // Đường dẫn đầy đủ
                    File.WriteAllBytes(savePathTemp, imageData);
                    // Gọi hàm covert ảnh webp sang định dạng jpg/png
                    return GenerateNewImageFormat_Core(savePathTemp, Path.GetExtension(fileName), true);
                }
                else // png, jpg
                {
                    using (MemoryStream ms = new MemoryStream(imageData))
                    {
                        try
                        {
                            // Load ảnh từ stream
                            using (System.Drawing.Image image = System.Drawing.Image.FromStream(ms))
                            {
                                if (fileName.EndsWith(".jpg", StringComparison.OrdinalIgnoreCase))
                                {
                                    // Lưu ảnh với định dạng JPG
                                    image.Save(savePath, ImageFormat.Jpeg);
                                    MyLogger.GetInstance().Info($"Ảnh đã được lưu dưới dạng JPG tại: {savePath}");
                                }
                                else
                                {
                                    // Lưu ảnh với định dạng png
                                    image.Save(savePath, ImageFormat.Png);
                                    MyLogger.GetInstance().Info($"Ảnh đã được lưu dưới dạng PNG tại: {savePath}");
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            MyLogger.GetInstance().Info($"Lỗi xử lý ảnh: {ex.Message}");
                            return string.Empty;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MyLogger.GetInstance().Warn(ex.Message);
                return string.Empty;
            }
            return savePath; ;
        }
        #endregion

        public static long ConvertStringToInt64(string str)
        {
            long rs;

            try
            {
                rs = Int64.Parse(str);
            }
            catch (Exception ex)
            {
                MyLogger.GetInstance().Warn(str);
                MyLogger.GetInstance().Warn(ex.ToString());
                rs = System.Int64.MinValue;
            }

            return rs;
        }

        public static float ConvertStringToFloat(string str)
        {
            if (string.IsNullOrEmpty(str))
            {
                return float.MinValue;
            }

            float rs;

            try
            {
                rs = float.Parse(str);
            }
            catch (Exception ex)
            {
                MyLogger.GetInstance().Warn(str);
                MyLogger.GetInstance().Warn(ex.ToString());
                rs = float.MinValue;
            }

            return rs;
        }

        /// <summary>
        /// Giá trị num trong kiểu int, nhưng đang được lưu kiểu long, ta convert sang string rồi convert sang int
        /// </summary>
        /// <param name="num"></param>
        /// <returns></returns>
        public static int ConvertLongToInt(long num)
        {
            return ConvertStringToInt32(num.ToString());
        }

        public static List<int> ConvertJsonArrayToListInt(string json)
        {
            List<string> lsStr = JsonConvert.DeserializeObject<List<string>>(json);
            List<int> lsInt = new List<int>();

            foreach(var str in lsStr)
            {
                lsInt.Add(Common.ConvertStringToInt32(str));
            }
            return lsInt;
        }

        public static void SetResultException(Exception ex, MySqlResultState result)
        {
            MyLogger.GetInstance().Warn(ex.ToString());
            result.State = EMySqlResultState.EXCEPTION;
            result.Message = ex.ToString();
        }

        /// <summary>
        /// Kiểm tra tham số request có null hay không
        /// str=null, empty hay "null" trả về true
        /// </summary>
        /// <param name=""></param>
        /// <returns></returns>
        public static Boolean ParameterOfURLQueryIsNullOrEmpty(string str)
        {
            if (string.IsNullOrEmpty(str))
                return true;
            if (str == "null")
                return true;

            return false;
        }

        #region Xử lý tiền
        // Làm tròn xuống tiền về bội số của 100. VD: 12345 -> 12300
        public static int FloorMoney(int money)
        {
            return money / 100 * 100;
        }

        // Helper: Format tiền với icon
        public static string ConvertIntToVNDFormat(decimal money)
        {
            return string.Format("{0:N0}", money);
        }

        public static string ConvertMoneyToTextWithIcon(decimal money)
        {
            return $"{ConvertIntToVNDFormat(money)}đ";
        }

        // Helper: Tính % discount
        public static int CalculateDiscountPercent(int original, int sale)
        {
            if (original <= 0) return 0;
            return (int)Math.Round((double)(original - sale) / original * 100);
        }
        #endregion

        #region Xử chung Item/model
        /// <summary>
        /// Lấy được đường dẫn tuyệt đối thư mục chứa media của item hoặc trả về null nếu không có.
        /// </summary>
        /// <returns></returns>
        public static string GetAbsoluteItemMediaFolderPath(int itemId)
        {
            string path = absoluteItemMediaFolderPath + itemId.ToString() + urlSeperator;
            if (!Directory.Exists(path))
            {
                //Directory.CreateDirectory(path);
                path = null;
            }
            return path;
        }

        public static string CreateAbsoluteItemMediaFolderPath(int itemId)
        {
            string path = absoluteItemMediaFolderPath + itemId.ToString() + urlSeperator;
            Directory.CreateDirectory(path);
            // Tạo thư mục 320
            Directory.CreateDirectory(absoluteItemMediaFolderPath + itemId.ToString() + Common.tail320);
            return path;
        }

        /// <summary>
        /// Lấy được đường dẫn tuyệt đối thư mục chứa media của model hoặc trả về null nếu không có.
        /// </summary>
        /// <returns></returns>
        public static string GetAbsoluteModelMediaFolderPath(int itemId)
        {
            string path = absoluteItemMediaFolderPath + itemId.ToString() + urlSeperator + "Model" + urlSeperator;
            //MyLogger.GetInstance().Debug(path);
            if (!Directory.Exists(path))
            {
                path = null;
            }
            return path;
        }

        public static string CreateAbsoluteModelMediaFolderPath(int itemId)
        {
            string path = absoluteItemMediaFolderPath + itemId.ToString() + urlSeperator + "Model" + urlSeperator;
            Directory.CreateDirectory(path);
            // Tạo thư mục 320
            Directory.CreateDirectory(absoluteItemMediaFolderPath + itemId.ToString() + urlSeperator + "Model" + tail320);
            return path;
        }

        /// <summary>
        /// Từ id item, lấy được đường dẫn tới ảnh dùng cho thẻ img
        /// </summary>
        /// <param name="itemId"></param>
        /// <returns></returns>
        public static List<string> GetItemImageSrc(int itemId)
        {
            List<string> src = new List<string>();
            string[] files = null;

            try
            {
                string path = absoluteItemMediaFolderPath + itemId.ToString() + urlSeperator;

                files = Directory.GetFiles(path);
            }
            catch(Exception)
            {
                return src;
            }

            string relPath = ItemMediaFolderPath + itemId.ToString() + urlSeperator;

            foreach (var file in files)
            {
                if (ImageExtensions.Contains(Path.GetExtension(file).ToLower()))
                {
                    src.Add(relPath + Path.GetFileName(file));
                }
            }
            SortSourceFile(src);
            return src;
        }

        // Từ src ảnh lấy được src phiên bản 320
        // path là tên gồm đường dẫn
        public static string Get320VersionOfImageSrc(string path)
        {
            // Nếu đã là phiên bản 320 bỏ qua
            if (path.Contains(Common.tail320))
                return path;
            // Nếu là NoImageThumbnail.png bỏ qua
            if (path.Contains("NoImageThumbnail"))
                return path;

            var fileNameWithoutExtention = Path.GetFileNameWithoutExtension(path);
            var fileExtention = Path.GetExtension(path);
            var fileDir = Path.GetDirectoryName(path);


            var newFileName = "";
            if (fileExtention != "png" &&
                fileExtention != "jpg")
            {
                newFileName = fileNameWithoutExtention + ".jpg";
            }
            else
            {
                newFileName = Path.GetFileName(path);
            }
            var newSrc = fileDir + Common.tail320 + Common.urlSeperator + newFileName;
            return newSrc;
        }

        //// Lấy ảnh đầu tiên của imageSrc cho nhanh
        //public static string GetFirstItemImageSrc(int itemId)
        //{
        //    string src = string.Empty;
        //    string[] files = null;

        //    try
        //    {
        //        string path = absoluteItemMediaFolderPath + itemId.ToString() + pathSeperator;

        //        files = Directory.GetFiles(path, "0.*"); // trả về file ảnh và video nếu có
        //    }
        //    catch (Exception)
        //    {
        //        return src;
        //    }

        //    string relPath = ItemMediaFolderPath + itemId.ToString() + pathSeperator;

        //    foreach (var file in files)
        //    { 
        //        if (ImageExtensions.Contains(Path.GetExtension(file).ToLower()))
        //        {
        //            src = relPath + Path.GetFileName(file);
        //            break;
        //        }
        //    }

        //    return src;
        //}

        // Lấy ảnh đầu tiên của imageSrc cho nhanh
        public static string GetFirstItemImageSrc(int itemId )
        {
            string src = string.Empty;
            string path = Common.absoluteItemMediaFolderPath + itemId.ToString() + @"/0.jpg";
            if(!File.Exists(path))
            {
                path = Common.absoluteItemMediaFolderPath + itemId.ToString() + @"/0.png";
                if (!File.Exists(path))
                {
                    path = Common.absoluteItemMediaFolderPath + itemId.ToString() + @"/0.jfif";
                    if (!File.Exists(path))
                        return src;
                }
            }
            src = ItemMediaFolderPath + itemId.ToString() + urlSeperator + Path.GetFileName(path);

            return src;
        }

        /// <summary>
        /// Từ id item, lấy được đường dẫn tới video dùng cho thẻ video
        /// </summary>
        /// <param name="itemId"></param>
        /// <returns></returns>
        public static string GetItemVideoSrc(int itemId)
        {
            string src= "";
            string[] files = null;

            try
            {
                string path = absoluteItemMediaFolderPath + itemId.ToString() + urlSeperator;

                files = Directory.GetFiles(path);
            }
            catch (Exception)
            {
                return src;
            }

            string relPath = ItemMediaFolderPath + itemId.ToString() + urlSeperator;

            foreach (var file in files)
            {
                if (VideoExtensions.Contains(Path.GetExtension(file).ToLower()))
                {
                    src = relPath + Path.GetFileName(file);
                    break;
                }
            }
            return src;
        }

        /// <summary>
        /// Từ id model, lấy được đường dẫn tới thumbnail dùng cho thẻ img
        /// </summary>
        /// <param name="itemId"></param>
        /// <returns></returns>
        public static string GetModelImageSrc(int itemId, int modelId)
        {
            string path = GetAbsoluteModelMediaFolderPath(itemId);
            if(path == null)
                return Common.srcNoImageThumbnail;

            string src = "";
            string relPath = ItemMediaFolderPath + itemId.ToString() + @"/Model/";

            // Model không có video nên không cần check
            string[] files = Directory.GetFiles(path, modelId.ToString() + ".*");
            if (files.Length != 0)
                src = relPath + Path.GetFileName(files[0]);
            else
                src = Common.srcNoImageThumbnail;
            return src;
        }
        #endregion

        #region Xử lý mã hóa login
        public const int SHA256Size = 64;

        /// <summary>
        /// Create a salt value.
        /// </summary>
        /// <returns>Salt value.</returns>
        public static byte[] CreateSalt()
        {
            // Generate a cryptographic random number.
            RNGCryptoServiceProvider rng = new RNGCryptoServiceProvider();
            byte[] buff = new byte[Common.SHA256Size];
            rng.GetBytes(buff);
            return buff;
        }

        /// <summary>
        /// Generate a hash value with a salt added to orignal input
        /// </summary>
        /// <param name="password"> Original input.</param>
        /// <param name="salt"> Salt value.</param>
        /// <returns>Byte array.</returns>
        public static byte[] GenerateSaltedHash(string password, byte[] salt)
        {
            HashAlgorithm algorithm = new SHA512Managed();
            byte[] plainText = Encoding.UTF8.GetBytes(password);
            byte[] plainTextWithSaltBytes = new byte[plainText.Length + salt.Length];
            Array.Copy(plainText, plainTextWithSaltBytes, plainText.Length);
            Array.Copy(salt, 0, plainTextWithSaltBytes, plainText.Length, salt.Length);

            return algorithm.ComputeHash(plainTextWithSaltBytes);
        }

        public static bool ByteArrayCompare(byte[] a1, byte[] a2)
        {
            if (a1.Length != a2.Length)
            {
                return false;
            }

            for (int i = 0; i < a1.Length; i++)
            {
                if (a1[i] != a2[i])
                {
                    return false;
                }
            }

            return true;
        }

        /// <summary>
        /// Tính toán giá trị băm SHA256 cho nội dung của một file.
        /// </summary>
        /// <param name="filePath">Đường dẫn đầy đủ đến file cần băm.</param>
        /// <returns>Giá trị băm SHA256 dưới dạng chuỗi hex, hoặc null nếu có lỗi.</returns>
        public static string CalculateSHA256FileHash(string filePath)
        {
            // 1. Kiểm tra tính hợp lệ của đường dẫn và file
            if (string.IsNullOrWhiteSpace(filePath) || !File.Exists(filePath))
            {
                MyLogger.GetInstance().Info($"Loi: Duong dan khong hop le hoac file khong ton tai {filePath}");
                return null;
            }

            try
            {
                // 2. Mở file để đọc theo luồng (Stream)
                // FileMode.Open: Mở file đã tồn tại.
                // FileAccess.Read: Chỉ đọc, không ghi.
                // FileShare.Read: Cho phép các tiến trình khác đọc file cùng lúc.
                using (var fileStream = File.OpenRead(filePath))
                {
                    // 3. Khởi tạo thuật toán băm SHA256
                    // Đối tượng SHA256 sẽ tự động dọn dẹp (Dispose) nhờ khối using
                    using (var sha256 = SHA256.Create())
                    {
                        // 4. Tính toán giá trị băm
                        // Tính toán băm từ luồng fileStream.
                        byte[] hashBytes = sha256.ComputeHash(fileStream);

                        // 5. Chuyển đổi mảng byte băm thành chuỗi hex
                        StringBuilder builder = new StringBuilder();
                        foreach (byte b in hashBytes)
                        {
                            // Chuyển mỗi byte sang chuỗi hex 2 ký tự (x2)
                            builder.Append(b.ToString("x2"));
                        }
                        MyLogger.GetInstance().Info($"SHA256 File hash: {builder.ToString()}");
                        return builder.ToString();
                    }
                }
            }
            catch (IOException ex)
            {
                MyLogger.GetInstance().Warn($"Loi I/O khi doc file: {ex.Message}");
                return null;
            }
            catch (Exception ex)
            {
                MyLogger.GetInstance().Warn($"Da xay ra loi khong xac dinh: {ex.Message}");
                return null;
            }
        }

        // Tính toán giá trị băm MD5
        static public string CalculateMd5FileHash(string filePath)
        {
            using (var md5 = MD5.Create())
            {
                using (var stream = File.OpenRead(filePath))
                {
                    byte[] hashBytes = md5.ComputeHash(stream); // 16 bytes

                    // Chuyển 16 bytes thành chuỗi hex 32 ký tự
                    string md5Hash = BitConverter.ToString(hashBytes).Replace("-", "").ToLowerInvariant();
                    MyLogger.GetInstance().Info(md5Hash);
                    return md5Hash;
                }
            }
        }
        #endregion

        #region Thời gian
        /// <summary>
        /// Định dạng: YYYY
        /// </summary>
        /// <param name="text"></param>
        /// <returns></returns>
        public static Boolean CheckYear(string text)
        {
            Int32 year;
            try
            {
                year = Int32.Parse(text);
            }
            catch (Exception ex)
            {
                MyLogger.GetInstance().Warn(ex.Message);
                return false;
            }
            if (year > 9999 || year < 1900)
                return false;

            return true;
        }

        /// <summary>
        /// Định dạng: M hoặc MM
        /// </summary>
        /// <param name="text"></param>
        /// <returns></returns>
        public static Boolean CheckMonth(string text)
        {
            Int32 month;
            try
            {
                month = Int32.Parse(text);
            }
            catch (Exception ex)
            {
                MyLogger.GetInstance().Warn(ex.Message);
                return false;
            }
            if (month > 12 || month < 1)
                return false;

            return true;
        }

        /// <summary>
        /// Định dạng D hoặc DD
        /// </summary>
        /// <param name="text"></param>
        /// <returns></returns>
        public static Boolean CheckDayOfMonth(string text)
        {
            Int32 day;
            try
            {
                day = Int32.Parse(text);
            }
            catch (Exception ex)
            {
                MyLogger.GetInstance().Warn(ex.Message);
                return false;
            }
            if (day > 31 || day < 1)
                return false;

            return true;
        }

        /// <summary>
        ///  Check text có thể convert sang dạng thời gian
        ///  03/08/1989 -> DD/MM/YYYY
        ///  3/8/1989 -> DD/MM/YYYY
        ///  8/1989 -> MM/YYYY
        ///  1989->YYYY
        /// </summary>
        /// <param name="text"></param>
        /// <param name="enableNullOrEmpty">True: Cho phép text là null hay empty</param>
        /// <returns></returns>
        public static Boolean CheckTimeValid(string text, Boolean enableNullOrEmpty)
        {
            if (string.IsNullOrEmpty(text))
            {
                if (enableNullOrEmpty)
                    return true;
                else
                    return false;
            }

            char[] delimiterChars = { '_', '.', '-', '/' };
            string[] words = text.Split(delimiterChars);
            Boolean isOk = true;
            do
            {
                int length = words.Length;
                if (length > 3 || length < 1)
                {
                    isOk = false;
                    break;
                }

                // Text dạng YYYY
                if (length == 1)
                {
                    if (!CheckYear(words[0]))
                    {
                        isOk = false;
                        break;
                    }
                }
                else if (length == 2) // Text dạng MM/YYYY
                {
                    if (!CheckMonth(words[0]) || !CheckYear(words[1]))
                    {
                        isOk = false;
                        break;
                    }
                }
                else // Text dạng DD/MM/YYYY
                {
                    if (!CheckDayOfMonth(words[0]) || !CheckMonth(words[1]) || !CheckYear(words[2]))
                    {
                        try
                        {
                            DateTime dt = DateTime.ParseExact(text, "dd/MM/yyyy", CultureInfo.InvariantCulture);
                        }
                        catch (Exception ex)
                        {
                            string ms = ex.Message;
                            isOk = false;
                        }
                    }
                }

            } while (false);

            if (!isOk)
            {
                return false;
            }
            return true;
        }

        public static long GetTimestampNow()
        {
            DateTime start = DateTime.Now;
            long timest = ((DateTimeOffset)start).ToUnixTimeSeconds();
            return timest;
        }

        public static long GetTimestamp(DateTime dt)
        {
            long timest = ((DateTimeOffset)dt).ToUnixTimeSeconds();
            return timest;
        }

        public static DateTime GetDateFromTimestamp(long timest)
        {
            DateTimeOffset dateTimeOffset = DateTimeOffset.FromUnixTimeSeconds(timest);
            DateTime dateTime = dateTimeOffset.LocalDateTime;
            return dateTime;
        }

        // input ex: "2025-08-14 13:40:52 +0700"
        public static DateTime LazadaParseCustomDateTime(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
            {
                return GetDefaultDateTime();
            }

            // nếu offset ở cuối có dạng +0700 thì thêm dấu ":" -> +07:00
            if (input.Length >= 5 && 
                (input[input.Length - 5] == '+' || input[input.Length - 5] == '-'))
            {
                input = input.Insert(input.Length - 2, ":");
            }

            string format = "yyyy-MM-dd HH:mm:ss zzz";

            if (DateTimeOffset.TryParseExact(input, format,
                                             CultureInfo.InvariantCulture,
                                             DateTimeStyles.None,
                                             out DateTimeOffset dto))
            {
                return dto.DateTime;   // trả về theo local time
            }

            return GetDefaultDateTime(); ;
        }

        public static string GetTimeNowddMMyyyy()
        {
            return DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");
        }

        public static string GetTimeNowyyyyMMddHHmmss(DateTime dt)
        {
            return dt.ToString("yyyy-MM-ddTHH:mm:ss");
        }

        // "2022-01-13 02:59:59" => 2022-01-13%2002%3A59%3A59
        public static string EncodeDatetimeTiki(string str)
        {
            return str.Replace(" ", "%20").Replace(":", "%3A");
        }

        // Trả giá trị mặc định là ngày sinh Sâu béo
        public static DateTime GetDefaultDateTime()
        {
            return new DateTime(2018, 8, 5);
        }

        public static DateTime ConvertStringToDateTime(string str)
        {
            // Trả giá trị mặc định là ngày sinh Sâu béo
            if (string.IsNullOrEmpty(str))
                return GetDefaultDateTime();

            return DateTime.ParseExact(str, "dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture);
        }
        #endregion

        #region Shopee
        #endregion

        #region Giảm kích thước ảnh về 320
        /// <summary> 
        /// Returns the image codec with the given mime type 
        /// </summary> 
        static private ImageCodecInfo GetEncoderInfo(string mimeType)
        {
            // Get image codecs for all image formats 
            ImageCodecInfo[] codecs = ImageCodecInfo.GetImageEncoders();

            // Find the correct image codec 
            for (int i = 0; i < codecs.Length; i++)
                if (codecs[i].MimeType == mimeType)
                    return codecs[i];

            return null;
        }

        /// <summary> 
        /// Saves an image as a jpeg image, with the given quality 
        /// </summary> 
        /// <param name="path"> Path to which the image would be saved. </param> 
        /// <param name="quality"> An integer from 0 to 100, with 100 being the highest quality. </param> 
        static void SaveJpeg(string path, System.Drawing.Image img, int quality)
        {
            try
            {
                // Encoder parameter for image quality 
                EncoderParameter qualityParam = new EncoderParameter(System.Drawing.Imaging.Encoder.Quality, quality);
                // JPEG image codec 
                ImageCodecInfo jpegCodec = GetEncoderInfo("image/jpeg");
                EncoderParameters encoderParams = new EncoderParameters(1);
                encoderParams.Param[0] = qualityParam;
                img.Save(path, jpegCodec, encoderParams);
                encoderParams.Dispose();
            }
            catch(Exception ex)
            {
                MyLogger.GetInstance().Warn("SaveJpeg called with: " + path);
                MyLogger.GetInstance().Warn(ex.Message);
            }
        }

        static System.Drawing.Image ResizeImage(System.Drawing.Image imgToResize, System.Drawing.Size size)
        {
            try
            {
                int sourceWidth = imgToResize.Width;
                int sourceHeight = imgToResize.Height;

                float nPercent = 0;
                float nPercentW = 0;
                float nPercentH = 0;

                nPercentW = ((float)size.Width / (float)sourceWidth);
                nPercentH = ((float)size.Height / (float)sourceHeight);

                if (nPercentH < nPercentW)
                    nPercent = nPercentH;
                else
                    nPercent = nPercentW;

                int destWidth = (int)(sourceWidth * nPercent);
                int destHeight = (int)(sourceHeight * nPercent);

                Bitmap b = new Bitmap(destWidth, destHeight);
                using (Graphics g = Graphics.FromImage((System.Drawing.Image)b))
                {
                    g.SmoothingMode = SmoothingMode.HighQuality;
                    g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                    g.PixelOffsetMode = PixelOffsetMode.HighQuality;
                    g.DrawImage(imgToResize, 0, 0, destWidth, destHeight);
                }
                return (System.Drawing.Image)b;
            }
            catch(Exception ex)
            {
                MyLogger.GetInstance().Warn("ResizeImage called");
                MyLogger.GetInstance().Warn(ex.Message);
            }
            return null;
        }

        // Từ thư mục sản phẩm gốc, sinh ra và lưu ảnh 320
        public static Boolean ReduceImageSizeFromFolder(string path)
        {
            string[] files = Directory.GetFiles(path);

            foreach (var f in files)
            {
                if (ImageExtensions.Contains(Path.GetExtension(f).ToLower()))
                {
                    if(!ReduceImageSizeTo320AndSave(f))
                    {
                        Thread.Sleep(2000);
                        // Thử lại 1 lần
                        if(!ReduceImageSizeTo320AndSave(f))
                        {
                            return false;
                        }
                    }
                }
            }
            return true;
        }

        /// <summary>
        /// Giảm kích thước ảnh về 320 và lưu vào thư mục tương ứng có thêm _320 VD: 570_320
        /// </summary>
        /// <param name="path">Đường dẫn và tên file gốc</param>
        public static Boolean ReduceImageSizeTo320AndSave(string path)
        {
            try
            {
                System.Drawing.Image myImage = null;
                System.Drawing.Image newImage = null;

                System.Drawing.Size size = new System.Drawing.Size(320, 320);
                string path320 = Get320PathFromOriginal(path, true);

                // First load the image somehow
                using (myImage = System.Drawing.Image.FromFile(path, true))
                {
                    using (newImage = ResizeImage(myImage, size))
                    {
                        if (newImage != null)
                        {
                            if (Path.GetExtension(path).ToLower() == ".png" ||
                                Path.GetExtension(path).ToLower() == ".jpg")
                            {
                                newImage.Save(path320);
                            }
                            else
                            {
                                SaveJpeg(path320, newImage, 100);
                            }
                        }
                    }
                }
            }
            catch(Exception ex)
            {
                MyLogger.GetInstance().Info("ReduceImageSizeAndSave Call with path: " + path);
                MyLogger.GetInstance().Warn(ex.Message);
                return false;
            }

            return true;
        }

        /// <summary>
        /// Có những ảnh kích thước lớn, 12MB, up ở Lazada sẽ báo lỗi. Ta giảm kích thước về khoảng nhỏ hơn 3MB
        /// Xóa ảnh lớn và lưu ảnh mới trùng tên.
        /// </summary>
        /// <param name="path">Đường dẫn và tên file</param>
        public static Boolean ReduceImageSizeToMediumAndSave(string path, double maximumMB)
        {
            try
            {
                do
                {
                    FileInfo fi = new FileInfo(path);
                    double sizeInMB = fi.Length / (1024.0 * 1024.0);
                    if (sizeInMB < maximumMB)
                    {
                        return true;
                    }

                    System.Drawing.Image myImage = null;
                    System.Drawing.Image newImage = null;

                    string tempFile = path + ".tmp";

                    // First load the image somehow
                    using (myImage = System.Drawing.Image.FromFile(path, true))
                    {
                        int divide = 2;
                        System.Drawing.Size size = new System.Drawing.Size(myImage.Width / divide,
                            myImage.Height / divide);

                        using (newImage = ResizeImage(myImage, size))
                        {
                            if (newImage != null)
                            {
                                if (Path.GetExtension(path).ToLower() == ".png" ||
                                    Path.GetExtension(path).ToLower() == ".jpg")
                                {
                                    newImage.Save(tempFile);
                                }
                                else
                                {
                                    SaveJpeg(tempFile, newImage, 100);
                                }
                            }
                        }
                    }

                    // --- Xóa file cũ và thay bằng file mới ---
                    File.Delete(path);
                    File.Move(tempFile, path);
                    Thread.Sleep(100);
                }
                while (true);
            }
            catch (Exception ex)
            {
                MyLogger.GetInstance().Info("ReduceImageSizeAndSave Call with path: " + path);
                MyLogger.GetInstance().Warn(ex.Message);
                return false;
            }

            return true;
        }
        #endregion

        #region Add water mark logo voi bé nhỏ vào giữa ảnh

        private static BitmapSource ToBitmapSource(DrawingImage source)
        {
            DrawingVisual drawingVisual = new DrawingVisual();
            DrawingContext drawingContext = drawingVisual.RenderOpen();
            drawingContext.DrawImage(source, new Rect(new System.Windows.Point(0, 0), new System.Windows.Size(source.Width, source.Height)));
            drawingContext.Close();

            RenderTargetBitmap bmp = new RenderTargetBitmap((int)source.Width, (int)source.Height, 96, 96, PixelFormats.Pbgra32);
            bmp.Render(drawingVisual);
            return bmp;
        }

        /// <summary>
        /// Thêm watermark logo voi bé nhỏ vào ảnh, xóa ảnh cũ thay bằng ảnh mới
        /// </summary>
        /// <param name="inputPathFull"> Đường dẫn cả tên file ảnh đầu vào</param>
        public static string AddWatermark_DeleteOriginalImageFunc(string inputPathFull)
        {
            string outputFileNameWithoutExtension = System.IO.Path.GetFileNameWithoutExtension(inputPathFull);
            BitmapImage bitmapLogo = new BitmapImage(
                new Uri(System.Web.HttpContext.Current.Server.MapPath(Common.MediaFolderPath) + @"\200_200LOGO.png"));
            BitmapImage bitmapInput = new BitmapImage();// new BitmapImage(new Uri(inputPathFull, UriKind.Absolute));

            using (var stream = File.OpenRead(inputPathFull))
            {
                bitmapInput.BeginInit();
                bitmapInput.StreamSource = stream;
                bitmapInput.CacheOption = BitmapCacheOption.OnLoad;
                bitmapInput.EndInit();
            }

            // Create a DrawingGroup to combine the ImageDrawing objects.
            DrawingGroup watermarkDrawings = new DrawingGroup();

            ImageDrawing watermark = new ImageDrawing();
            watermark.ImageSource = bitmapLogo;
            watermark.Rect = new Rect((bitmapInput.PixelWidth - bitmapLogo.PixelWidth) / 2,
                                        (bitmapInput.PixelHeight - bitmapLogo.PixelHeight) / 2,
                                        bitmapLogo.PixelWidth, bitmapLogo.PixelHeight);

            watermarkDrawings.Children.Add(watermark);
            watermarkDrawings.Opacity = 0.3;

            ImageDrawing inputImage = new ImageDrawing();
            inputImage.Rect = new Rect(0, 0, bitmapInput.PixelWidth, bitmapInput.PixelHeight);
            inputImage.ImageSource = bitmapInput;

            DrawingGroup imageDrawings = new DrawingGroup();
            imageDrawings.Children.Add(inputImage);
            imageDrawings.Children.Add(watermarkDrawings);

            DrawingImage drawingImageSource = new DrawingImage(imageDrawings);

            drawingImageSource.Freeze();
            // Xóa ảnh cũ
            // Tên file ảnh mới do có thể thay đổi định dạng, thay đổi đuôi
            System.IO.File.Delete(inputPathFull);
            //string outputPathFull = string.Empty;
            string newPathFile = string.Empty;
            if (System.IO.Path.GetExtension(inputPathFull).ToLower() == ".png")
            {
                newPathFile = inputPathFull;
                var encoderPNG = new PngBitmapEncoder();
                encoderPNG.Frames.Add(BitmapFrame.Create(ToBitmapSource(drawingImageSource)));
                using (FileStream stream = new FileStream(newPathFile, FileMode.Create))
                    encoderPNG.Save(stream);
            }
            else
            {
                newPathFile = System.IO.Path.ChangeExtension(inputPathFull, ".jpg");
                var encoderJPG = new JpegBitmapEncoder();
                encoderJPG.Frames.Add(BitmapFrame.Create(ToBitmapSource(drawingImageSource)));
                using (FileStream stream = new FileStream(newPathFile, FileMode.Create))
                    encoderJPG.Save(stream);
            }
            return newPathFile;
        }

        //// Thêm logo voi bé nhỏ, xóa ảnh gốc, và thêm phiên bản thu nhỏ 320
        //// Hàm chỉ gọi 1 lần trong đời do thư mục ảnh chưa được add logo, thêm phiên bản thu nhỏ 320
        //static public void AddWatermark_DeleteOriginalImageFunc_ReduceSize_Folder(string folderPath)
        //{
        //    try
        //    {
        //        List<string> ls = new List<string>();
        //        GetAllMediaFilesIncludeSubfolderDontSort(ls,
        //            folderPath,
        //            1);
        //        foreach (var fi in ls)
        //        {
        //            AddWatermark_DeleteOriginalImageFunc(fi);
        //            ReduceImageSizeAndSave(fi);
        //        }
        //    }
        //    catch(Exception ex)
        //    {
        //        MyLogger.GetInstance().Debug(ex.Message);
        //    }

        //}
        #endregion

        #region Xử lý video
        /// <summary>
        /// Trích xuất khung hình đầu tiên của video và lưu dưới dạng ảnh.
        /// </summary>
        /// <param name="videoPath">Đường dẫn đầy đủ đến file video (ví dụ: video.mp4).</param>
        /// <param name="outputPath">Đường dẫn đầy đủ để lưu ảnh đầu ra (ví dụ: thumbnail.jpg).</param>
        /// <returns>empty nếu thành công, ngược lại nếu thất bại.</returns>
        public static string ExtractFirstFrame(string videoPath, string outputPath)
        {
            // Kiểm tra tính hợp lệ của đường dẫn
            if (!File.Exists(videoPath))
            {
                string error = $"Loi: File video khong ton tai tai duong dan: {videoPath}";
                MyLogger.GetInstance().Info(error);
                return error;
            }

            // Đảm bảo thư mục đầu ra tồn tại
            var outputDirectory = Path.GetDirectoryName(outputPath);
            if (!Directory.Exists(outputDirectory))
            {
                Directory.CreateDirectory(outputDirectory);
            }

            try
            {
                // 1. Khởi tạo đối tượng Engine (sử dụng FFmpeg)
                var engine = new Engine();

                // 2. Định nghĩa file input và output cho MediaToolkit
                var inputFile = new MediaFile { Filename = videoPath };
                var outputFile = new MediaFile { Filename = outputPath };

                // 3. Khởi tạo tùy chọn trích xuất
                var options = new ConversionOptions();

                // Đặt thời gian bắt đầu trích xuất là 0 (khung hình đầu tiên)
                options.Seek = TimeSpan.FromSeconds(0);

                // 4. Thực hiện việc trích xuất
                // Get Thumbnail chỉ trích xuất một khung hình tại thời điểm Seek
                engine.GetThumbnail(inputFile, outputFile, options);

                MyLogger.GetInstance().Info($"Trich xuat thanh cong anh duoc luu tai: {outputPath}");
                return string.Empty;
            }
            catch (Exception ex)
            {
                string error = $"Loi trong qua trinh trich xuat: {ex.Message}";
                MyLogger.GetInstance().Warn(error);
                return error;
            }
        }
        #endregion

        #region Encode/Decode base64
        public static string Base64Encode(string plainText)
        {
            var plainTextBytes = System.Text.Encoding.UTF8.GetBytes(plainText);
            return System.Convert.ToBase64String(plainTextBytes);
        }

        public static string Base64Decode(string base64EncodedData)
        {
            var base64EncodedBytes = System.Convert.FromBase64String(base64EncodedData);
            return System.Text.Encoding.UTF8.GetString(base64EncodedBytes);
        }
        #endregion

        // Thay thế 3 hoặc nhiều dấu xuống dòng liên tiếp bằng 2 dấu xuống dòng
        public static string ReplaceMoreNewLineCharacterByTwo(string input)
        {
            if (string.IsNullOrEmpty(input))
                return input;

            // 1. Chuẩn hóa xuống dòng: chuyển tất cả về \n
            input = input.Replace("\r\n", "\n").Replace("\r", "\n");

            // 2. Rút gọn các dòng trống: thay 3+ dòng trống bằng 2 dòng trống
            string result = Regex.Replace(input, @"\n{3,}", "\n\n");

            return result.Trim(); // bỏ khoảng trắng đầu/cuối nếu có
        }

        // Thay thế 3 hoặc nhiều dấu xuống dòng liên tiếp bằng 1 dấu xuống dòng
        public static string ReplaceMoreNewLineCharacterByOne(string input)
        {
            if (string.IsNullOrEmpty(input))
                return input;

            // 1. Chuẩn hóa xuống dòng: chuyển tất cả về \n
            input = input.Replace("\r\n", "\n").Replace("\r", "\n");

            // 2. Rút gọn các dòng trống: thay 2+ dòng trống bằng 1 dòng trống
            string result = Regex.Replace(input, @"\n{2,}", "\n");

            return result.Trim(); // bỏ khoảng trắng đầu/cuối nếu có
        }

        // Xóa tag html<>, "&nbsp;", "&nbsp" nhiều ký tự xuống dòng giữ lại 2
        public static string CleanHtml_ByTwo(string input)
        {
            if (string.IsNullOrEmpty(input))
                return input;

            // 1. Xóa tất cả thẻ HTML
            string noTags = Regex.Replace(input, "<.*?>", "");
            // 2. Xóa các dạng &nbsp;, &nbsp (không phân biệt chữ hoa thường)
            string noNbsp = Regex.Replace(noTags, @"&nbsp;?", "", RegexOptions.IgnoreCase);

            return ReplaceMoreNewLineCharacterByTwo(noNbsp); // bỏ khoảng trắng đầu/cuối nếu có
        }

        // Xóa tag html<>, "&nbsp;", "&nbsp" nhiều ký tự xuống dòng giữ lại chỉ 1
        public static string CleanHtml_ByOne(string input)
        {
            if (string.IsNullOrEmpty(input))
                return input;

            // 1. Xóa tất cả thẻ HTML
            string noTags = Regex.Replace(input, "<.*?>", "");
            // 2. Xóa các dạng &nbsp;, &nbsp (không phân biệt chữ hoa thường)
            string noNbsp = Regex.Replace(noTags, @"&nbsp;?", "", RegexOptions.IgnoreCase);

            return ReplaceMoreNewLineCharacterByOne(noNbsp); // bỏ khoảng trắng đầu/cuối nếu có
        }

        /// <summary>
        /// Tạo slug SEO-friendly từ tên sản phẩm (giữ nguyên tiếng Việt + chữ hoa/thường, chỉ thay space)
        /// VD: "Sách Doraemon Tập 1 - Bìa Mềm" -> "Sách-Doraemon-Tập-1-Bìa-Mềm"
        /// Giống Shopee: giữ nguyên dấu tiếng Việt, chữ hoa
        /// </summary>
        /// <summary>
        /// Generate SEO-friendly slug từ text (bỏ dấu tiếng Việt, lowercase, chỉ giữ chữ-số-dấu gạch ngang)
        /// VD: "Bộ Sách Doraemon Tập 1" → "bo-sach-doraemon-tap-1"
        /// </summary>
        public static string GenerateSlug(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return string.Empty;

            // Bỏ dấu tiếng Việt
            text = RemoveVietnameseDiacritics(text);

            // Lowercase
            text = text.ToLower().Trim();

            // Thay khoảng trắng thành -
            text = Regex.Replace(text, @"\s+", "-");

            // Bỏ ký tự đặc biệt, chỉ giữ chữ cái, số, dấu gạch ngang
            text = Regex.Replace(text, @"[^a-z0-9\-]", "");

            // Bỏ dấu - thừa (nếu có nhiều dấu - liên tiếp)
            text = Regex.Replace(text, @"-+", "-");

            // Trim dấu - ở đầu/cuối
            text = text.Trim('-');

            return text;
        }

        public static string GenerateSlugId(string name, int id)
        {
            return $"{GenerateSlug(name)}-{id}";
        }

        public static string GenerateSanPhamUrlForCustomer(string name, int id)
        {
            return $"/San-Pham/{GenerateSlugId(name, id)}";
        }

        public static string GenerateAbsoluteSanPhamUrlForCustomer(string name, int id)
        {
            return $"{Common.httpsVoiBeNho}/San-Pham/{GenerateSlugId(name, id)}";
        }

        /// <summary>
        /// Lấy phần cuối cùng của Category
        /// - Nếu có dấu ">", lấy phần sau dấu ">" cuối cùng
        /// - Thêm prefix "Sách " nếu chưa có
        /// Example: "Sách tiếng Việt>Sách văn học>Truyện cổ tích" → "Sách Truyện cổ tích"
        /// </summary>
        public static string GenerateCategoryFromTikiCategory(string categoryName)
        {
            if (string.IsNullOrWhiteSpace(categoryName))
                return string.Empty;

            string processedName = categoryName.Trim();

            // Nếu có dấu ">", lấy phần sau dấu ">" cuối cùng
            if (processedName.Contains(">"))
            {
                int lastIndex = processedName.LastIndexOf('>');
                processedName = processedName.Substring(lastIndex + 1).Trim();
            }

            // Thêm prefix "Sách " nếu chưa có
            if (!processedName.StartsWith("Sách ", StringComparison.OrdinalIgnoreCase) &&
                !processedName.StartsWith("Sách", StringComparison.OrdinalIgnoreCase))
            {
                processedName = "Sách " + processedName;
            }

            return GenerateSlug(processedName);
        }

        /// <summary>
        /// Convert ảnh sang WebP, resize và nén với chất lượng chỉ định
        /// </summary>
        /// <param name="sourcePath">Đường dẫn ảnh gốc</param>
        /// <param name="destPath">Đường dẫn lưu WebP</param>
        /// <param name="maxSize">Kích thước max (width hoặc height), giữ tỷ lệ</param>
        /// <param name="quality">Chất lượng 0-100</param>
        /// <summary>
        /// Convert ảnh sang WebP với quality và maxSize chỉ định
        /// </summary>
        /// <param name="sourcePath">Đường dẫn ảnh nguồn</param>
        /// <param name="destPath">Đường dẫn ảnh đích</param>
        /// <param name="maxSize">Kích thước tối đa (width/height)</param>
        /// <param name="quality">Chất lượng WebP (0-100)</param>
        /// <param name="forceResize">True = bắt buộc resize ngay cả với WebP (dùng cho thumbnail), False = WebP giữ nguyên ảnh gốc (copy)</param>
        public static Boolean ConvertToWebP(string sourcePath, string destPath, uint maxSize, uint quality, bool forceResize = false)
        {
            try
            {
                using (MagickImage image = new MagickImage(sourcePath))
                {
                    bool isWebP = image.Format == MagickFormat.WebP;

                    // Nếu ĐÃ là WebP + KHÔNG force resize → LUÔN giữ nguyên ảnh gốc (copy, không re-encode)
                    if (isWebP && !forceResize)
                    {
                        // Check nếu source và dest giống nhau → skip (tránh File.Copy throw exception)
                        string sourceFullPath = Path.GetFullPath(sourcePath);
                        string destFullPath = Path.GetFullPath(destPath);

                        if (sourceFullPath.Equals(destFullPath, StringComparison.OrdinalIgnoreCase))
                        {
                            MyLogger.GetInstance().Info($"Skip copy WebP (source = dest): {sourcePath} (size: {image.Width}x{image.Height}, quality: {image.Quality}%)");
                            return true;
                        }

                        File.Copy(sourcePath, destPath, true);
                        MyLogger.GetInstance().Info($"Keep original WebP (no re-encode): {sourcePath} → {destPath} (size: {image.Width}x{image.Height}, quality: {image.Quality}%)");
                        return true;
                    }

                    // Resize nếu cần (cho non-WebP HOẶC WebP với forceResize=true)
                    bool needResize = image.Width > maxSize || image.Height > maxSize;
                    if (needResize)
                    {
                        MagickGeometry geometry = new MagickGeometry(maxSize, maxSize);
                        geometry.IgnoreAspectRatio = false; // Giữ tỷ lệ
                        image.Resize(geometry);
                    }

                    // Set quality và format
                    image.Quality = quality;
                    image.Format = MagickFormat.WebP;

                    // Save
                    image.Write(destPath);
                }
            }
            catch (Exception ex)
            {
                MyLogger.GetInstance().Warn($"ConvertToWebP failed: {sourcePath} -> {destPath}. Error: {ex.Message}");
                return false;
            }
            return true;
        }

        /// <summary>
        /// Convert ảnh SanPham sang WebP: 1000x1000 (80%) + thumbnail 320x320 (80%), tạo thư mục thumbnail nếu chưa có
        /// Sau khi convert thành công sẽ xóa ảnh gốc
        /// </summary>
        /// <param name="originalImagePath">Đường dẫn ảnh gốc (JPG/PNG)</param>
        /// <returns>Tuple (width, height, fileName) - kích thước và tên file WebP, hoặc (0, 0, "") nếu fail</returns>
        /// <summary>
        /// Detect MIME type thực tế của ảnh từ file bytes (magic number)
        /// </summary>
        /// <param name="imageBytes">Byte array của ảnh</param>
        /// <returns>MIME type string (image/webp, image/jpeg, image/png, image/gif)</returns>
        private static string DetectImageMediaType(byte[] imageBytes)
        {
            if (imageBytes == null || imageBytes.Length < 12)
            {
                return "image/unknown";
            }

            // WebP: RIFF....WEBP (bytes 0-3: RIFF, bytes 8-11: WEBP)
            if (imageBytes.Length >= 12 &&
                imageBytes[0] == 0x52 && imageBytes[1] == 0x49 &&
                imageBytes[2] == 0x46 && imageBytes[3] == 0x46 &&
                imageBytes[8] == 0x57 && imageBytes[9] == 0x45 &&
                imageBytes[10] == 0x42 && imageBytes[11] == 0x50)
            {
                return "image/webp";
            }

            // JPEG: FF D8 FF
            if (imageBytes[0] == 0xFF && imageBytes[1] == 0xD8 && imageBytes[2] == 0xFF)
            {
                return "image/jpeg";
            }

            // PNG: 89 50 4E 47 0D 0A 1A 0A
            if (imageBytes.Length >= 8 &&
                imageBytes[0] == 0x89 && imageBytes[1] == 0x50 &&
                imageBytes[2] == 0x4E && imageBytes[3] == 0x47 &&
                imageBytes[4] == 0x0D && imageBytes[5] == 0x0A &&
                imageBytes[6] == 0x1A && imageBytes[7] == 0x0A)
            {
                return "image/png";
            }

            // GIF: 47 49 46 38 (GIF8)
            if (imageBytes.Length >= 4 &&
                imageBytes[0] == 0x47 && imageBytes[1] == 0x49 &&
                imageBytes[2] == 0x46 && imageBytes[3] == 0x38)
            {
                return "image/gif";
            }

            return "image/unknown";
        }

        public static (uint width, uint height, string fileName) ConvertSanPhamImageToWebP_Thumbnail(
            string originalImagePath)
        {
            try
            {
                string directory = Path.GetDirectoryName(originalImagePath);
                string fileNameWithoutExt = Path.GetFileNameWithoutExtension(originalImagePath);
                string ext = Path.GetExtension(originalImagePath).ToLower();

                // Path cho WebP full size (1000x1000, 80%)
                string webpFullPath = Path.Combine(directory, fileNameWithoutExt + webpExtension);

                // Check xem có cần convert không
                bool needConvert = false;
                string tempOriginalPath = null;

                if (ext == ".webp")
                {
                    // File đã có extension .webp → check MIME type thực tế
                    byte[] imageBytes = File.ReadAllBytes(originalImagePath);
                    string actualMediaType = DetectImageMediaType(imageBytes);

                    if (actualMediaType != "image/webp")
                    {
                        // Nội dung KHÔNG phải WebP (JPEG/PNG/GIF có extension .webp)
                        // → Cần convert, nhưng phải rename temp vì output path trùng input path
                        MyLogger.GetInstance().Info($"File has .webp extension but content is {actualMediaType}, converting: {originalImagePath}");

                        tempOriginalPath = originalImagePath + ".temp";
                        File.Move(originalImagePath, tempOriginalPath);
                        needConvert = true;
                    }
                    else
                    {
                        // Nội dung là WebP → bỏ qua convert
                        MyLogger.GetInstance().Info($"File is already WebP, skip convert: {originalImagePath}");
                        needConvert = false;
                    }
                }
                else
                {
                    // Extension khác .webp (jpg, png, gif...) → convert bình thường
                    needConvert = true;
                }

                if (needConvert)
                {
                    string sourceImagePath = tempOriginalPath ?? originalImagePath;
                    bool convertSuccess = ConvertToWebP(sourceImagePath, webpFullPath, 1000, 80);

                    if (!convertSuccess)
                    {
                        MyLogger.GetInstance().Warn($"ConvertSanPhamImageToWebP_Thumbnail failed to convert image to WebP: {sourceImagePath}");

                        // Rollback nếu đã rename temp
                        if (tempOriginalPath != null && File.Exists(tempOriginalPath))
                        {
                            File.Move(tempOriginalPath, originalImagePath);
                        }

                        return (0, 0, string.Empty);
                    }

                    // Xóa file gốc/temp sau khi convert thành công
                    if (tempOriginalPath != null && File.Exists(tempOriginalPath))
                    {
                        File.Delete(tempOriginalPath);
                        MyLogger.GetInstance().Info($"Deleted temp file after convert: {tempOriginalPath}");
                    }
                    else if (File.Exists(originalImagePath) && !originalImagePath.Equals(webpFullPath, StringComparison.OrdinalIgnoreCase))
                    {
                        File.Delete(originalImagePath);
                        MyLogger.GetInstance().Info($"Deleted original image: {originalImagePath}");
                    }
                }

                // Path cho WebP thumbnail (320x320, 80%)
                // Tìm hoặc tạo thư mục _320 ngang hàng với thư mục gốc
                string parentDir = Directory.GetParent(directory).FullName;
                string folderName = new DirectoryInfo(directory).Name;
                string thumbFolder = Path.Combine(parentDir, folderName + Common.tail320);

                if (!Directory.Exists(thumbFolder))
                    Directory.CreateDirectory(thumbFolder);

                string webpThumbPath = Path.Combine(thumbFolder, fileNameWithoutExt + ".webp");

                // Convert từ WebP full size → WebP thumbnail (forceResize=true để resize WebP)
                bool thumbConvertSuccess = ConvertToWebP(webpFullPath, webpThumbPath,
                    320, 80, forceResize: true);
                if (!thumbConvertSuccess)
                {
                    MyLogger.GetInstance().Warn($"ConvertSanPhamImageToWebP failed to convert thumbnail: {webpFullPath}");
                    return (0, 0, string.Empty);
                }

                // Đọc kích thước ảnh WebP full size
                uint width = 0, height = 0;
                using (var image = new ImageMagick.MagickImage(webpFullPath))
                {
                    width = image.Width;
                    height = image.Height;
                }

                MyLogger.GetInstance().Info($"Converted to WebP: {originalImagePath} -> {webpFullPath} ({width}x{height})");
                return (width, height, fileNameWithoutExt + ".webp");
            }
            catch (Exception ex)
            {
                MyLogger.GetInstance().Warn($"ConvertSanPhamImageToWebP failed: {originalImagePath}. Error: {ex.Message}");
            }
            return (0, 0, string.Empty);
        }

        /// <summary>
        /// Extract poster thumbnail từ video và convert sang WebP 320px
        /// Tên file poster hardcode: video_poster.webp (chỉ lưu phiên bản 320 trong thư mục _320)
        /// </summary>
        /// <param name="videoFilePath">Đường dẫn đầy đủ đến video file</param>
        /// <param name="videoPosterName">Tên file poster (VD: video_poster.webp)</param>
        /// <returns>Tuple (width, height) - kích thước video gốc hoặc (1920, 1080) nếu fail</returns>
        public static (uint width, uint height) ExtractVideoPoster(string videoFilePath, string videoPosterName)
        {
            try
            {
                string directory = Path.GetDirectoryName(videoFilePath);
                string tempJpgPath = Path.Combine(directory, "temp_poster.jpg");

                // Extract frame từ video tại giây thứ 1 + lấy metadata
                var inputFile = new MediaToolkit.Model.MediaFile { Filename = videoFilePath };
                uint videoWidth = 0, videoHeight = 0;

                using (var engine = new MediaToolkit.Engine())
                {
                    // Lấy metadata video để biết kích thước thực tế
                    engine.GetMetadata(inputFile);
                    // Giả sử frameSize trả về chuỗi "1920x1080"
                    string frameSize = inputFile.Metadata.VideoData.FrameSize;
                    MyLogger.GetInstance().Info($"frameSize of video: {frameSize}");

                    // Tìm các nhóm chữ số trong chuỗi
                    var match = Regex.Match(frameSize, @"(\d+)x(\d+)");

                    if (match.Success)
                    {
                        videoWidth = uint.Parse(match.Groups[1].Value);  // 1920
                        videoHeight = uint.Parse(match.Groups[2].Value); // 1080
                    }

                    // Extract frame tại giây thứ 1
                    var options = new MediaToolkit.Options.ConversionOptions { Seek = TimeSpan.FromSeconds(1) };
                    var outputFile = new MediaToolkit.Model.MediaFile { Filename = tempJpgPath };
                    engine.GetThumbnail(inputFile, outputFile, options);
                }

                // Tạo thư mục _320 nếu chưa có (ngang hàng với thư mục gốc)
                string parentDir = Directory.GetParent(directory).FullName;
                string folderName = new DirectoryInfo(directory).Name;
                string thumbFolder = Path.Combine(parentDir, folderName + Common.tail320);

                if (!Directory.Exists(thumbFolder))
                    Directory.CreateDirectory(thumbFolder);

                // Convert JPG → WebP 320px trong thư mục _320
                string webpThumbPath = Path.Combine(thumbFolder, videoPosterName);
                bool thumbConvertSuccess = ConvertToWebP(tempJpgPath, webpThumbPath, 320, 80);
                if (thumbConvertSuccess)
                {
                    MyLogger.GetInstance().Warn($"ExtractVideoPoster failed: {videoFilePath}.");
                    return (0, 0);
                }

                // Xóa temp JPG
                if (File.Exists(tempJpgPath))
                {
                    File.Delete(tempJpgPath);
                }

                MyLogger.GetInstance().Info($"Generated video poster: {videoPosterName} ({videoWidth}x{videoHeight})");
                return (videoWidth, videoHeight);
            }
            catch (Exception ex)
            {
                MyLogger.GetInstance().Warn($"ExtractVideoPoster failed: {videoFilePath}. Error: {ex.Message}");
            }
            return (0, 0);
        }

        /// <summary>
        /// Convert tên sản phẩm tiếng Việt thành slug URL-friendly
        /// VD: "Harry Potter và Hòn Đá Phù Thủy" -> "harry-potter-va-hon-da-phu-thuy"
        /// </summary>
        /// <param name="text">Text cần convert</param>
        /// <param name="maxLength">Độ dài tối đa (mặc định 120 chars - phù hợp với hầu hết tên sách)</param>
        public static string ConvertToSlug(string text, int maxLength = 120)
        {
            if (string.IsNullOrWhiteSpace(text))
                return string.Empty;

            // Lowercase
            text = text.ToLower().Trim();

            // Bỏ dấu tiếng Việt
            text = text.Replace("á", "a").Replace("à", "a").Replace("ả", "a").Replace("ã", "a").Replace("ạ", "a")
                       .Replace("ă", "a").Replace("ắ", "a").Replace("ằ", "a").Replace("ẳ", "a").Replace("ẵ", "a").Replace("ặ", "a")
                       .Replace("â", "a").Replace("ấ", "a").Replace("ầ", "a").Replace("ẩ", "a").Replace("ẫ", "a").Replace("ậ", "a")
                       .Replace("é", "e").Replace("è", "e").Replace("ẻ", "e").Replace("ẽ", "e").Replace("ẹ", "e")
                       .Replace("ê", "e").Replace("ế", "e").Replace("ề", "e").Replace("ể", "e").Replace("ễ", "e").Replace("ệ", "e")
                       .Replace("í", "i").Replace("ì", "i").Replace("ỉ", "i").Replace("ĩ", "i").Replace("ị", "i")
                       .Replace("ó", "o").Replace("ò", "o").Replace("ỏ", "o").Replace("õ", "o").Replace("ọ", "o")
                       .Replace("ô", "o").Replace("ố", "o").Replace("ồ", "o").Replace("ổ", "o").Replace("ỗ", "o").Replace("ộ", "o")
                       .Replace("ơ", "o").Replace("ớ", "o").Replace("ờ", "o").Replace("ở", "o").Replace("ỡ", "o").Replace("ợ", "o")
                       .Replace("ú", "u").Replace("ù", "u").Replace("ủ", "u").Replace("ũ", "u").Replace("ụ", "u")
                       .Replace("ư", "u").Replace("ứ", "u").Replace("ừ", "u").Replace("ử", "u").Replace("ữ", "u").Replace("ự", "u")
                       .Replace("ý", "y").Replace("ỳ", "y").Replace("ỷ", "y").Replace("ỹ", "y").Replace("ỵ", "y")
                       .Replace("đ", "d");

            // Bỏ ký tự đặc biệt, chỉ giữ chữ, số, khoảng trắng
            text = System.Text.RegularExpressions.Regex.Replace(text, @"[^a-z0-9\s-]", "");

            // Thay nhiều khoảng trắng liên tiếp = 1 khoảng trắng
            text = System.Text.RegularExpressions.Regex.Replace(text, @"\s+", " ").Trim();

            // Thay khoảng trắng = dấu gạch ngang
            text = text.Replace(" ", "-");

            // Thay nhiều dấu gạch ngang liên tiếp = 1 dấu
            text = System.Text.RegularExpressions.Regex.Replace(text, @"-+", "-");

            // Giới hạn độ dài
            if (text.Length > maxLength)
            {
                text = text.Substring(0, maxLength);
                // Cắt ở dấu gạch ngang cuối để tránh chữ bị cắt nửa
                int lastDash = text.LastIndexOf('-');
                if (lastDash > 0)
                    text = text.Substring(0, lastDash);
            }

            return text;
        }

        /// <summary>
        /// Tạo tên file có ý nghĩa từ tên sản phẩm + tên file gốc
        /// VD: "Harry Potter" + "Ảnh Bìa.jpg" -> "harry-potter-anh-bia.jpg"
        /// Nếu trùng tên (không kể extension) thì file cũ sẽ bị xóa và thay thế
        /// </summary>
        /// <param name="productName">Tên sản phẩm</param>
        /// <param name="originalFileName">Tên file gốc (có extension)</param>
        /// <returns>Filename: {slug-san-pham}-{slug-ten-file}{extension}</returns>
        public static string GenerateImageFileName(string productName, string originalFileName)
        {
            // Slug tên sản phẩm (max 120 chars để còn chỗ cho tên file)
            string productSlug = ConvertToSlug(productName, 120);
            if (string.IsNullOrWhiteSpace(productSlug))
                productSlug = "san-pham";

            // Tách extension và tên file gốc
            string extension = Path.GetExtension(originalFileName);
            string fileNameWithoutExt = Path.GetFileNameWithoutExtension(originalFileName);

            // Slug tên file gốc (max 20 chars)
            if(fileNameWithoutExt == "0")
            {
                fileNameWithoutExt = "bia";
            }
            else
            {
                fileNameWithoutExt = "trang-" + fileNameWithoutExt;
            }    
            string fileSlug = ConvertToSlug(fileNameWithoutExt, 20);
            if (string.IsNullOrWhiteSpace(fileSlug))
                fileSlug = "image";

            // Ghép: {product-slug}-{file-slug}{extension}
            // Thêm chuỗi ngẫu nhiên 5 ký tự để tránh trùng tên file dù 1 file được up lại nhiều lần.
            // Tên sẽ cần sửa thủ công sau
            return $"{productSlug}-{fileSlug}-{GenerateRandomOrderCodeString(5)}{extension}";
        }

        /// <summary>
        /// Tạo tên file có ý nghĩa từ tên sản phẩm
        /// VD: "Harry Potter" -> "harry-potte.mp4"
        /// Nếu trùng tên (không kể extension) thì file cũ sẽ bị xóa và thay thế
        /// </summary>
        /// <param name="productName">Tên sản phẩm</param>
        /// <returns>Filename: {slug-san-pham}-{slug-ten-file}{extension}</returns>
        public static string GenerateVideoFileName(string productName, string originalFileName)
        {
            // Slug tên sản phẩm (max 120 chars để còn chỗ cho tên file)
            string productSlug = ConvertToSlug(productName, 120);

            // Tách extension và tên file gốc
            string extension = Path.GetExtension(originalFileName);

            // Thêm chuỗi ngẫu nhiên 5 ký tự để tránh trùng tên file dù 1 file được up lại nhiều lần.
            // Tên sẽ cần sửa thủ công sau
            return $"{productSlug}-{GenerateRandomOrderCodeString(5)}{extension}";
        }

        /// <summary>
        /// Đọc JSON từ Request body và deserialize thành object
        /// (MVC 5 không hỗ trợ [FromBody] attribute)
        /// </summary>
        /// <typeparam name="T">Kiểu object cần deserialize</typeparam>
        /// <param name="request">HttpRequestBase từ controller</param>
        /// <returns>Deserialized object hoặc null nếu lỗi/không có data</returns>
        public static async Task<T> ReadJsonFromRequestBody<T>(HttpRequestBase request) where T : class
        {
            if (request.ContentLength <= 0)
            {
                return null;
            }

            try
            {
                request.InputStream.Position = 0; // Reset stream position
                using (var reader = new System.IO.StreamReader(request.InputStream))
                {
                    string json = await reader.ReadToEndAsync();
                    if (!string.IsNullOrEmpty(json))
                    {
                        return Newtonsoft.Json.JsonConvert.DeserializeObject<T>(json);
                    }
                }
            }
            catch (Exception ex)
            {
                MyLogger.GetInstance().Warn($"Error reading JSON from request body: {ex.Message}");
            }

            return null;
        }

        #region Order Code Generator

        /// <summary>
        /// Bộ ký tự cho mã đơn hàng (loại bỏ 0, 1, O, I để tránh nhầm lẫn khi đọc)
        /// </summary>
        private const string ORDER_CODE_CHARSET = "23456789ABCDEFGHJKLMNPQRSTUVWXYZ";

        /// <summary>
        /// Random generator (thread-safe với lock)
        /// </summary>
        private static readonly Random _orderCodeRandom = new Random();
        private static readonly object _orderCodeLock = new object();

        /// <summary>
        /// Sinh mã đơn hàng format: YYMMDDXXXXX
        /// Ví dụ: "260731A3K9RA"
        /// </summary>
        /// <returns>Mã đơn hàng 12 ký tự</returns>
        public static string GenerateOrderCode()
        {
            // YYMMDD (6 ký tự)
            string datePrefix = DateTime.Now.ToString("yyMMdd");

            // Random 6 ký tự từ ORDER_CODE_CHARSET
            string randomPart = GenerateRandomOrderCodeString(6);

            return $"{datePrefix}{randomPart}";
        }

        /// <summary>
        /// Sinh chuỗi random từ ORDER_CODE_CHARSET (thread-safe)
        /// </summary>
        /// <param name="length">Độ dài chuỗi random</param>
        /// <returns>Chuỗi random gồm các ký tự trong ORDER_CODE_CHARSET</returns>
        private static string GenerateRandomOrderCodeString(int length)
        {
            char[] result = new char[length];

            lock (_orderCodeLock)
            {
                for (int i = 0; i < length; i++)
                {
                    result[i] = ORDER_CODE_CHARSET[_orderCodeRandom.Next(ORDER_CODE_CHARSET.Length)];
                }
            }

            return new string(result);
        }

        public static long GenerateRandomMincodeLong()
        {
            lock (_orderCodeLock) // ← Lock trực tiếp _random, bỏ _lock riêng!
            {
                long timestamp = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
                int randomPart = _orderCodeRandom.Next(1000, 9999);
                return (timestamp * 10000) + randomPart;
            }
        }
        #endregion

        #region String Utilities
        /// <summary>
        /// Loại bỏ dấu tiếng Việt (chuyển về không dấu)
        /// VD: "Nội dung chuyển khoản" → "Noi dung chuyen khoan"
        /// </summary>
        /// <param name="text">Chuỗi cần chuyển đổi</param>
        /// <returns>Chuỗi không dấu</returns>
        public static string RemoveVietnameseDiacritics(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return text;

            // Normalize và loại bỏ dấu (tách dấu ra khỏi chữ cái)
            var normalized = text.Normalize(System.Text.NormalizationForm.FormD);
            var sb = new System.Text.StringBuilder();

            foreach (char c in normalized)
            {
                // Bỏ các ký tự dấu (combining marks)
                if (System.Globalization.CharUnicodeInfo.GetUnicodeCategory(c) != System.Globalization.UnicodeCategory.NonSpacingMark)
                {
                    sb.Append(c);
                }
            }

            // Thay đ/Đ (không bị normalize)
            return sb.ToString()
                .Replace("đ", "d")
                .Replace("Đ", "D");
        }

        /// <summary>
        /// Xóa các ký tự thuộc danh sách chỉ định, sau đó gộp nhiều khoảng trắng thành 1
        /// </summary>
        /// <param name="input">Chuỗi cần lọc</param>
        /// <param name="charactersToRemove">Danh sách ký tự cần xóa (VD: "+*")</param>
        /// <returns>Chuỗi đã loại bỏ các ký tự trong danh sách và gộp khoảng trắng</returns>
        public static string RemoveCharactersInList(string input, string charactersToRemove)
        {
            if (string.IsNullOrEmpty(input) || string.IsNullOrEmpty(charactersToRemove))
                return input;

            // Không dùng Regex character class: '-' trong chuỗi sẽ thành khoảng ký tự (vd ",-–")
            var removeSet = new HashSet<char>(charactersToRemove);
            var sb = new System.Text.StringBuilder(input.Length);
            foreach (char c in input)
                sb.Append(removeSet.Contains(c) ? ' ' : c);
            string result = sb.ToString();

            // Thay nhiều khoảng trắng liên tiếp = 1 khoảng trắng
            result = Regex.Replace(result, @"\s+", " ").Trim();

            return result;
        }
        #endregion

        /// <summary>
        /// Convert độ tuổi từ tháng → năm và format thành text
        /// VD: "2-5 tuổi", "Từ 3 tuổi", "Đến 6 tuổi", "4 tuổi", ""
        /// </summary>
        public static string GetAgeRangeText(int? minAge, int? maxAge)
        {
            // 1. Cả hai null hoặc -1 → ""
            if ((!minAge.HasValue || minAge.Value == -1 || minAge.Value == 0) &&
                (!maxAge.HasValue || maxAge.Value == -1 || maxAge.Value == 0))
            {
                return "";
            }

            // 2. Convert tháng → năm (làm tròn xuống)
            int minYears = (minAge.HasValue && minAge.Value != -1) ? (int)Math.Floor(minAge.Value / 12.0) : -1;
            int maxYears = (maxAge.HasValue && maxAge.Value != -1) ? (int)Math.Floor(maxAge.Value / 12.0) : -1;

            // 3. Chỉ có max → "Đến X tuổi"
            if (!minAge.HasValue || minAge.Value == -1 || minAge.Value == 0)
            {
                return $"Đến {maxYears} tuổi";
            }

            // 4. Chỉ có min → "Từ X tuổi"
            if (!maxAge.HasValue || maxAge.Value == -1 || maxAge.Value == 0)
            {
                return $"Từ {minYears} tuổi";
            }

            // 5. Min = Max → "X tuổi"
            if (minYears == maxYears)
            {
                return $"{minYears} tuổi";
            }

            // 6. Min khác Max → "X-Y tuổi"
            return $"{minYears}-{maxYears} tuổi";
        }

        // Kiểm tra sản phẩm có phải combo/bộ không từ tên
        public static bool IsComboOrSet(string name)
        {
            bool isComboOrSet = !string.IsNullOrWhiteSpace(name) &&
                (name.IndexOf("combo", StringComparison.OrdinalIgnoreCase) >= 0 ||
                 name.IndexOf("bộ", StringComparison.OrdinalIgnoreCase) >= 0);
            return isComboOrSet;
        }
    }
}
