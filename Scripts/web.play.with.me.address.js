let administrativeAddressObject; // địa giới hành chính
//let addressObj; // Đối tượng địa chỉ hiển thị trên modal

// Config cho localStorage cache
const ADDRESS_CACHE_CONFIG = {
    KEY: "vnAddressData",
    VERSION: "1.0"  // Tăng lên khi có thay đổi địa chỉ hành chính
};

// Chỉ gọi 1 lần, vì option không thay đổi
function AddProvince() {
    if (administrativeAddressObject == null)
        return;
    let list = document.getElementById("province-list");
    let length = administrativeAddressObject.length;

    for (let i = 0; i < length; i++) {
        let option = document.createElement("option");
        option.value = administrativeAddressObject[i].province;
        list.appendChild(option);
    }
}

// So sánh tên địa giới: bỏ khoảng trắng thừa, không phân biệt hoa thường, đồng nhất unicode dựng sẵn/tổ hợp
function NormalizeAddressName(name) {
    return (name || "").normalize("NFC").trim().replace(/s+/g, " ").toLowerCase();
}

// Trả về null nếu người dùng nhập tỉnh chưa có trong danh sách
function FindProvince(name) {
    if (administrativeAddressObject == null)
        return null;
    let key = NormalizeAddressName(name);
    return administrativeAddressObject.find(e => NormalizeAddressName(e.province) === key) || null;
}

// Lấy data từ localStorage (nếu version khớp)
function GetAddressFromCache() {
    try {
        const cached = localStorage.getItem(ADDRESS_CACHE_CONFIG.KEY);
        if (!cached) return null;

        const data = JSON.parse(cached);

        // Chỉ check version - không cần expiry vì data này rất ít thay đổi
        if (data.version === ADDRESS_CACHE_CONFIG.VERSION) {
            return data.addresses;
        }

        // Version không khớp → xóa cache cũ
        localStorage.removeItem(ADDRESS_CACHE_CONFIG.KEY);
        return null;
    } catch (e) {
        console.warn("Không đọc được localStorage:", e);
        return null;
    }
}

// Lưu data vào localStorage
function SaveAddressToCache(addresses) {
    try {
        const cacheData = {
            version: ADDRESS_CACHE_CONFIG.VERSION,
            addresses: addresses
        };
        localStorage.setItem(ADDRESS_CACHE_CONFIG.KEY, JSON.stringify(cacheData));
    } catch (e) {
        // localStorage full hoặc disabled → bỏ qua, vẫn hoạt động bình thường
        console.warn("Không lưu được localStorage:", e);
    }
}

async function GetAdministrativeAddress() {
    // Bước 1: Thử lấy từ cache trước
    let addresses = GetAddressFromCache();
    if (addresses) {
        if (DEBUG){
            console.log("✓ Load địa chỉ từ localStorage cache");
        }
        return addresses;
    }
    try {
        // Bước 2: Cache miss → load từ server
        if (DEBUG) {
            console.log("→ Load địa chỉ từ server...");
        }
        const searchParams = new URLSearchParams();
        let query = "/Home/GetAdministrativeAddress";

        const responseDB = await RequestHttpPostPromise(searchParams, query);

        // Bước 3: Lưu vào cache cho lần sau
        addresses = JSON.parse(responseDB.responseText);
        SaveAddressToCache(addresses);
        if (DEBUG) {
            console.log("✓ Đã cache địa chỉ vào localStorage");
        }
    } catch (e) {
        console.warn("Lỗi khi parse/cache địa chỉ:", e);
    }

    return addresses;
}

// Thay đổi tỉnh, add xã tương ứng vào datalist
function AddSubDistrict() {
    let province = FindProvince(document.getElementById("province").value);
    if (province == null)
        return;

    let list = document.getElementById("subdistrict-list");
    let length = province.subdistricts.length;
    for (let i = 0; i < length; i++) {
        let option = document.createElement("option");
        option.value = province.subdistricts[i];
        list.appendChild(option);
    }
}

function DeleteSubDistrict() {
    document.getElementById("subdistrict-list").replaceChildren();
    document.getElementById("subdistrict").value = "";

    // Xóa detail-subdistrict
    document.getElementById("detail-subdistrict").value = "";
}

function ChangeProvince() {
    let ele = document.getElementById("province");
    let province = FindProvince(ele.value);
    // Gõ khớp với danh sách thì lấy đúng tên chuẩn, ngược lại giữ giá trị người dùng nhập
    ele.value = province != null ? province.province : ele.value.trim();

    DeleteSubDistrict();
    AddSubDistrict();
}

function ChangeSubDistrict() {
    // let ele = document.getElementById("subdistrict");
    // let key = NormalizeAddressName(ele.value);
    // let province = FindProvince(document.getElementById("province").value);
    // let matched = province != null
    //     ? province.subdistricts.find(e => NormalizeAddressName(e) === key)
    //     : undefined;
    // ele.value = matched !== undefined ? matched : ele.value.trim();

    // Xóa detail-subdistrict
    document.getElementById("detail-subdistrict").value = "";
}

function GetFocus(ele) {
    ele.style.border = "1px solid rgba(0,0,0,.14)";
}

// Ẩn modal và set giá trị input về ban đầu
function RefreshModalCustomerInfor() {
    // Ẩn modal
    document.getElementById("modal-customer-infor").style.display = "none";

    // Set giá trị input về ban đầu
    document.getElementById("customer-name").value = "";
    document.getElementById("phone-number").value = "";
    document.getElementById("province").value = "";
    DeleteSubDistrict();
    document.getElementById("check-default").checked = false;

}

// isCreate: true là thêm mới thông tin địa chỉ
// false: Cập nhật thông tin cũ
// isModalUnder: true, có modal bên dưới, cần tăng zindex = 2 ngược lại không cần
async function ShowCustomerInforModal(isCreate, isModalUnder, addressObj) {

    if (administrativeAddressObject == null) {
        // Lấy dữ liệu tỉnh, xã từ db
        administrativeAddressObject = await GetAdministrativeAddress();
        AddProvince();
    }
    let ele = document.getElementById("modal-customer-infor");
    if (isCreate) {
        ele.style.display = "block";
        if (isModalUnder) {
            ele.style.zIndex = 2;
        }
    }
    else {
        ele.style.display = "block";
        // mặc định có modal ở dưới
        ele.style.zIndex = 2;
        // Hiển thị thông tin địa chỉ
        //let obj = listCustomerInforCookieObject[currentIndexInforUpdateObject];
        document.getElementById("customer-name").value = addressObj.name;
        document.getElementById("phone-number").value = addressObj.phone;
        document.getElementById("province").value = addressObj.province;

        DeleteSubDistrict();
        AddSubDistrict();
        document.getElementById("subdistrict").value = addressObj.subdistrict;
        document.getElementById("detail-subdistrict").value = addressObj.detail;
        document.getElementById("check-default").checked = Boolean(addressObj.defaultAdd);
    }
}

// Kiểm tra thông tin tên, sdt, địa chỉ khách nhập đã chính xác
function ValidCustomerInforInput() {
    let isOk = true;
    // Check tên
    if (isEmptyOrSpaces(document.getElementById("customer-name").value)) {
        document.getElementById("customer-name").style.border = "1px solid red";
        isOk = false;
    }
    // Check số điện thoại di động
    let phoneNumber = document.getElementById("phone-number").value;
    if (!CheckValidSDT(phoneNumber)) {
        document.getElementById("phone-number").style.border = "1px solid red";
        isOk = false;
    }

    // Check tỉnh
    if (isEmptyOrSpaces(document.getElementById("province").value)) {
        document.getElementById("province").style.border = "1px solid red";
        isOk = false;
    }

    // Check xã
    if (isEmptyOrSpaces(document.getElementById("subdistrict").value)) {
        document.getElementById("subdistrict").style.border = "1px solid red";
        isOk = false;
    }

    // Check chi tiết
    if (isEmptyOrSpaces(document.getElementById("detail-subdistrict").value)) {
        document.getElementById("detail-subdistrict").style.border = "1px solid red";
        isOk = false;
    }
    return isOk;
}

// Tạo obj từ input
function CreateAddressObjFromInput() {
    let isDefault = 1;
    if (!document.getElementById("check-default").checked) {
        isDefault = 0;
    }
    let obj = new objCustomerAddressInforFromInput(
        document.getElementById("customer-name").value,
        document.getElementById("phone-number").value,
        document.getElementById("province").value.trim(),
        document.getElementById("subdistrict").value.trim(),
        document.getElementById("detail-subdistrict").value,
        isDefault
    );

    return obj;
}

async function InsertAddress(obj) {
    const searchParams = new URLSearchParams();
    searchParams.append("address", JSON.stringify(obj));
    let query = "/Customer/InsertAddress";

    return await RequestHttpPostPromise(searchParams, query);
}

async function UpdateAddress(obj) {
    const searchParams = new URLSearchParams();
    searchParams.append("address", JSON.stringify(obj));
    let query = "/Customer/UpdateAddress";

    return await RequestHttpPostPromise(searchParams, query);
}

async function DeleteAddress(obj) {
    const searchParams = new URLSearchParams();
    searchParams.append("address", JSON.stringify(obj));
    let query = "/Customer/DeleteAddress";

    return await RequestHttpPostPromise(searchParams, query);
}
