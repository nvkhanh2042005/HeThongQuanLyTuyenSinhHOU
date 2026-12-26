# 🎓 HỆ THỐNG QUẢN LÝ TUYỂN SINH HOU

**Ứng dụng web quản lý tuyển sinh hệ đào tạo trực tuyến** được xây dựng bằng ASP.NET Core MVC, hỗ trợ quản lý hồ sơ thí sinh, đăng ký nguyện vọng, nhập điểm thi, xét tuyển tự động, tra cứu kết quả và thống kê tuyển sinh.

> **Môn học:** Lập trình Web nâng cao – IT38  
> **Trường:** Đại học Mở Hà Nội (HOU)  
> **Lớp:** CLHT422  
> **Năm thực hiện:** 2026

---

## 📌 1. Giới thiệu dự án

Hệ thống quản lý tuyển sinh HOU được xây dựng nhằm tin học hóa quy trình tuyển sinh cho hệ đào tạo trực tuyến.

Ứng dụng cho phép thí sinh chủ động đăng ký tài khoản, khai báo hồ sơ cá nhân, đăng ký tối đa 3 nguyện vọng và tra cứu kết quả tuyển sinh.

Đối với cán bộ tuyển sinh, hệ thống cung cấp các chức năng quản lý trường, khoa, ngành, đợt tuyển sinh, nhập điểm thi, thực hiện xét tuyển tự động và theo dõi thống kê.

Dự án được phát triển theo mô hình **ASP.NET Core MVC**, sử dụng Entity Framework Core để quản lý cơ sở dữ liệu SQL Server.

## ✨ 2. Các chức năng chính

### 👨‍🎓 Dành cho thí sinh (Candidate)

- Đăng ký, đăng nhập và đăng xuất tài khoản.
- Khai báo và cập nhật hồ sơ thí sinh.
- Quản lý thông tin cá nhân, CCCD, khu vực và đối tượng ưu tiên.
- Đăng ký tối đa 3 nguyện vọng trong mỗi đợt tuyển sinh.
- Lựa chọn trường, ngành và tổ hợp xét tuyển.
- Xóa và thay đổi thứ tự nguyện vọng.
- Theo dõi trạng thái xét tuyển của từng nguyện vọng.
- Tra cứu kết quả tuyển sinh.

### 🛠️ Dành cho cán bộ tuyển sinh (Staff)

- Quản lý danh sách trường.
- Quản lý khoa theo từng trường.
- Quản lý ngành đào tạo, chỉ tiêu và điểm sàn.
- Quản lý tổ hợp môn xét tuyển.
- Quản lý các đợt tuyển sinh.
- Tìm kiếm thông tin thí sinh.
- Nhập và cập nhật điểm thi của thí sinh.
- Thực hiện xét tuyển tự động.
- Quản lý kết quả trúng tuyển và không trúng tuyển.
- Xem thống kê tuyển sinh theo trường, khoa và ngành.

### 🌐 Chức năng dành cho khách

- Xem thông tin tuyển sinh.
- Xem danh sách ngành đang tuyển.
- Tra cứu kết quả tuyển sinh công khai bằng số CCCD.

---

## ⚙️ 3. Công nghệ sử dụng

| Công nghệ | Vai trò |
|---|---|
| C# | Ngôn ngữ lập trình chính |
| ASP.NET Core MVC (.NET 9) | Xây dựng ứng dụng web |
| Entity Framework Core 9 | ORM, thao tác cơ sở dữ liệu |
| SQL Server / LocalDB | Hệ quản trị cơ sở dữ liệu |
| ASP.NET Core Identity | Xác thực và quản lý tài khoản |
| Razor View | Xây dựng giao diện phía server |
| HTML5, CSS3, JavaScript | Phát triển giao diện |
| Bootstrap 5 | Thiết kế giao diện responsive |
| Fetch API (AJAX) | Xử lý yêu cầu bất đồng bộ |
| jQuery Validation | Kiểm tra dữ liệu phía client |
| Flatpickr | Lựa chọn ngày tháng |
| IMemoryCache | Lưu cache dữ liệu thống kê |
| Visual Studio 2022 | Môi trường phát triển |
| Git & GitHub | Quản lý mã nguồn |

---

## 🏗️ 4. Kiến trúc hệ thống

Dự án sử dụng mô hình **Model – View – Controller (MVC)**, giúp phân chia rõ ràng các thành phần và trách nhiệm trong ứng dụng.

- **Models:** Quản lý các thực thể và dữ liệu nghiệp vụ như thí sinh, trường, khoa, ngành, điểm thi, nguyện vọng và đợt tuyển sinh.
- **Views:** Xây dựng giao diện hiển thị bằng Razor View.
- **Controllers:** Tiếp nhận request, xử lý nghiệp vụ và điều hướng dữ liệu.
- **Data:** Quản lý DbContext, Migration và dữ liệu khởi tạo.
- **Services:** Tách biệt các nghiệp vụ xử lý xét tuyển và thống kê.

### Các thành phần nghiệp vụ chính

| Thành phần | Chức năng |
|---|---|
| Profile | Quản lý hồ sơ thí sinh |
| Schools | Quản lý trường |
| Faculties | Quản lý khoa |
| Majors | Quản lý ngành |
| AdmissionRounds | Quản lý đợt tuyển sinh |
| Applications | Quản lý nguyện vọng |
| ExamScores | Quản lý điểm thi |
| AdmissionService | Xử lý thuật toán xét tuyển |
| Lookup | Tra cứu kết quả |
| StatisticsService | Thống kê và quản lý cache |

---

## 🧠 5. Thuật toán xét tuyển tự động

Một trong những chức năng trọng tâm của hệ thống là xét tuyển tự động theo phương pháp **lọc ảo**, dựa trên nguyên lý ghép cặp ổn định Gale–Shapley.

### 5.1. Công thức tính điểm xét tuyển

Điểm xét tuyển của một nguyện vọng được tính bằng:

```text
Điểm xét tuyển = Tổng điểm 3 môn theo tổ hợp
               + Điểm ưu tiên khu vực
               + Điểm ưu tiên đối tượng
```

**Điểm ưu tiên khu vực:**

| Khu vực | Điểm cộng |
|---|---:|
| KV1 | +0,75 |
| KV2-NT | +0,50 |
| KV2 | +0,25 |
| KV3 | 0 |

**Điểm ưu tiên đối tượng:**

| Đối tượng | Điểm cộng |
|---|---:|
| Nhóm UT1 | +2,00 |
| Nhóm UT2 | +1,00 |

### 5.2. Quy trình xét tuyển

1. Tính điểm xét tuyển cho từng nguyện vọng.
2. Loại các nguyện vọng thiếu điểm thi, dưới điểm sàn hoặc thuộc thí sinh đã trúng tuyển ở đợt trước.
3. Đưa thí sinh vào hàng đợi để xét theo thứ tự nguyện vọng.
4. Mỗi ngành sắp xếp thí sinh theo điểm xét tuyển giảm dần và giữ trong phạm vi chỉ tiêu.
5. Thí sinh không được giữ ở ngành đã đăng ký sẽ tiếp tục được xét ở nguyện vọng tiếp theo.
6. Khi quá trình xét tuyển kết thúc, hệ thống cập nhật kết quả và điểm chuẩn của từng ngành.

### 5.3. Nguyên tắc đảm bảo

- Mỗi thí sinh chỉ trúng tuyển tối đa một ngành.
- Mỗi ngành không vượt quá chỉ tiêu được giao.
- Ưu tiên điểm xét tuyển cao hơn.
- Khi bằng điểm, ưu tiên thứ tự nguyện vọng cao hơn, sau đó xét thời gian đăng ký sớm hơn.
- Thứ tự nguyện vọng không được cộng thêm điểm xét tuyển.

---

## 🔐 6. Bảo mật hệ thống

Hệ thống triển khai các cơ chế bảo mật cơ bản:

- ASP.NET Core Identity quản lý tài khoản và mật khẩu.
- Mật khẩu được băm trước khi lưu vào cơ sở dữ liệu.
- Phân quyền theo hai vai trò Candidate và Staff.
- Chống CSRF bằng Anti-forgery Token.
- Chống XSS thông qua cơ chế mã hóa HTML của Razor.
- Cookie đăng nhập sử dụng HttpOnly, Secure và SameSite.
- Khóa tài khoản trong 5 phút sau 5 lần đăng nhập sai.
- Kiểm tra và xác thực dữ liệu ở cả phía client và server.
- Hạn chế truy cập trái phép vào dữ liệu hồ sơ và nguyện vọng của thí sinh khác.
- Sử dụng ràng buộc khóa ngoại và chỉ mục duy nhất để bảo đảm tính toàn vẹn dữ liệu.

---

## 🚀 7. Hướng dẫn cài đặt và chạy dự án

### 7.1. Yêu cầu môi trường

Cần chuẩn bị:

- Windows 10/11.
- Visual Studio 2022.
- Workload ASP.NET and Web Development.
- .NET SDK 9.0.
- SQL Server Express LocalDB.
- SQL Server Management Studio (không bắt buộc).

### 7.2. Clone repository

Mở Terminal hoặc Git Bash và chạy:

```bash
git clone https://github.com/nvkhanh2042005/HeThongQuanLyTuyenSinhHOU.git
```

Di chuyển vào thư mục dự án:

```bash
cd HeThongQuanLyTuyenSinhHOU
```

### 7.3. Mở project

Mở file solution:

```text
TuyenSinhOnline.sln
```

Sử dụng Visual Studio 2022 để mở dự án.

Thực hiện Restore NuGet Packages để tải các thư viện cần thiết.

### 7.4. Cấu hình cơ sở dữ liệu

Mở file:

```text
appsettings.json
```

Kiểm tra chuỗi kết nối `DefaultConnection`.

Cấu hình mặc định sử dụng SQL Server LocalDB:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=aspnet-TuyenSinhOnline;Trusted_Connection=True;MultipleActiveResultSets=true"
  }
}
```

**Lưu ý:** Có thể giữ nguyên chuỗi kết nối hiện tại trong repository nếu đang sử dụng LocalDB mặc định.

### 7.5. Khởi tạo cơ sở dữ liệu

Trong Visual Studio, mở:

```text
Tools
→ NuGet Package Manager
→ Package Manager Console
```

Chạy lệnh:

```powershell
Update-Database
```

Entity Framework Core sẽ sử dụng các Migration để tạo cơ sở dữ liệu và các bảng tương ứng.

### 7.6. Chạy ứng dụng

Trong Visual Studio:

1. Chọn project `TuyenSinhOnline` làm Startup Project.
2. Chọn profile HTTPS.
3. Nhấn `F5` hoặc `Ctrl + F5`.

Khi chạy lần đầu trong môi trường Development, hệ thống khởi tạo vai trò, tài khoản cán bộ và dữ liệu demo theo cấu hình của dự án.

---

## 🔑 8. Tài khoản đăng nhập Demo

Hệ thống cung cấp tài khoản mẫu để kiểm tra các chức năng.

| Vai trò | Email | Mật khẩu |
|---|---|---|
| Cán bộ tuyển sinh | canbo@tuyensinh.edu.vn | CanBo@123 |
| Thí sinh | thisinh01@demo.vn | ThiSinh@123 |

Các tài khoản thí sinh demo được tạo từ `thisinh01@demo.vn` đến `thisinh07@demo.vn`, sử dụng chung mật khẩu `ThiSinh@123`.

> **Lưu ý:** Đây là tài khoản phục vụ thử nghiệm trên môi trường Development, không sử dụng các thông tin này trong môi trường thực tế.

---

## 🧪 9. Kiểm thử hệ thống

Nhóm đã thực hiện kiểm thử thủ công theo các luồng nghiệp vụ chính và các trường hợp biên.

Một số trường hợp kiểm thử tiêu biểu:

- Đăng ký và đăng nhập tài khoản.
- Kiểm tra khóa tài khoản khi nhập sai mật khẩu.
- Kiểm tra phân quyền Candidate và Staff.
- Kiểm tra dữ liệu CCCD không hợp lệ hoặc bị trùng.
- Không cho phép đăng ký quá 3 nguyện vọng.
- Không cho phép đăng ký nguyện vọng khi đợt tuyển sinh đã đóng.
- Kiểm tra thay đổi thứ tự nguyện vọng.
- Kiểm tra dữ liệu điểm thi ngoài phạm vi 0–10.
- Kiểm tra Anti-forgery Token.
- Kiểm tra điều kiện chạy xét tuyển.
- Đối chiếu kết quả và điểm chuẩn theo bộ dữ liệu demo.
- Kiểm tra tra cứu kết quả và dữ liệu thống kê.
- Kiểm tra giao diện responsive trên thiết bị di động.
- Kiểm tra khả năng chống XSS.

**Kết quả:** 17 trường hợp kiểm thử thủ công được ghi nhận đạt theo báo cáo bài tập lớn.

---

## 🔮 10. Hướng phát triển

Một số định hướng phát triển trong tương lai:

- Bổ sung chức năng gửi email xác nhận tài khoản và thông báo kết quả.
- Xây dựng chức năng quên mật khẩu.
- Hỗ trợ nhập và xuất dữ liệu tuyển sinh bằng Excel.
- Sử dụng Redis hoặc SQL Server Distributed Cache khi triển khai nhiều máy chủ.
- Xây dựng RESTful Web API.
- Phát triển ứng dụng di động hỗ trợ thí sinh tra cứu.
- Bổ sung Unit Test và Integration Test.
- Triển khai ứng dụng lên máy chủ thực tế.
- Bổ sung biểu đồ trực quan cho chức năng thống kê.

---

## 👥 11. Thành viên thực hiện

**Nhóm thực hiện gồm 5 thành viên – Lớp CLHT422**

| STT | Họ và tên | Nhiệm vụ |
|---|---|---|
| 1 | Vũ Thành Đạt | Nhóm trưởng, thiết kế CSDL, thuật toán xét tuyển, tích hợp hệ thống |
| 2 | Đoàn Đức Định | Xác thực, phân quyền, quản lý hồ sơ và bảo mật |
| 3 | Trần Quang Hậu | Quản lý trường, khoa, ngành và đợt tuyển sinh |
| 4 | Trần Đức Hoành | Quản lý nguyện vọng và nhập điểm thi |
| 5 | Ninh Xuân Huấn | Tra cứu kết quả, thống kê, giao diện và kiểm thử |

**Giảng viên hướng dẫn:** TS. Thái Thanh Tùng

---

## 📚 12. Tài liệu tham khảo

- [ASP.NET Core Documentation](https://learn.microsoft.com/aspnet/core)
- [Entity Framework Core Documentation](https://learn.microsoft.com/ef/core/)
- [ASP.NET Core Identity](https://learn.microsoft.com/aspnet/core/security/authentication/identity)
- [Bootstrap Documentation](https://getbootstrap.com/docs/)
- [Flatpickr Documentation](https://flatpickr.js.org/)
- Gale, D. & Shapley, L. S. (1962), *College Admissions and the Stability of Marriage*.

---

**© 2026 – Bài tập lớn môn Lập trình Web nâng cao IT38 – Trường Đại học Mở Hà Nội.**
