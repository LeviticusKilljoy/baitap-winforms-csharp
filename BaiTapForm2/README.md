# BaiTapForm2

Bộ bài tập **Windows Forms (.NET 8)** môn Lập trình C# / Thiết kế hệ thống.

## Cấu trúc thư mục

- `BaiTapForm2.csproj` — File cấu hình project .NET 8 Windows Forms
- `Program.cs` — Điểm khởi chạy ứng dụng (mặc định mở `FrmPhuongTrinhBac1`)
- `FrmPhuongTrinhBac1.cs` — Giải phương trình bậc 1 ($ax + b = 0$)
- `FrmLietKeSoNguyenTo.cs` — Liệt kê các số nguyên tố $\le n$
- `FrmTimSoDao.cs` — Tìm số đảo ngược của một số nguyên
- `FrmTongDaySo.cs` — Tính tổng dãy số $1 + 2 + \dots + n$
- `FrmTongDaySoHam.cs` — Tính tổng dãy số $1 + 2 + \dots + n$ sử dụng hàm
- `BaiTapTuan2.docx` — Tài liệu bài tập tuần 2
- `screenshots/` — Ảnh chụp các sơ đồ mô hình hóa hệ thống (Use Case, ERD, Class, Sequence) — xem chi tiết tại [screenshots/README.md](./screenshots/README.md)

## Cách chạy

### Visual Studio
1. Mở `BaiTapForm2.csproj` bằng Visual Studio 2022 trở lên.
2. Nhấn **F5** (hoặc **Ctrl + F5**) để build và chạy.

### .NET CLI
```bash
dotnet run --project BaiTapForm2.csproj
```

> **Lưu ý:** Để chạy một Form khác khi khởi động, sửa dòng `Application.Run(new ...());` trong `Program.cs`.
