<p align="center">
  <img src="branding/linux/hicolor/128x128/apps/playnite-personal.png" width="96" alt="Playnite Personal icon">
</p>

<h1 align="center">Playnite Personal</h1>

<p align="center">
  Bản cá nhân hoá của <a href="https://github.com/JosefNemec/Playnite">Playnite</a>: trình quản lý và khởi chạy thư viện game (Steam, Epic, GOG, EA, Ubisoft, Battle.net, giả lập...) trong một giao diện duy nhất.
</p>

<p align="center">
  <a href="https://github.com/toilabaothien19-web/Playnite-Personal/releases/latest"><b>⬇ Tải bản mới nhất</b></a>
</p>

---

## Khác gì so với Playnite gốc

- Chỉ có **Desktop mode**, đã bỏ Fullscreen mode.
- Không có màn hình chờ (splash screen) khi khởi động.
- Không có nút/menu ủng hộ (Patreon, Ko-fi).
- Icon riêng.
- **Portable**: không cần cài đặt, mọi dữ liệu nằm trong thư mục của chương trình.
- Tách biệt hoàn toàn với Playnite chính thức: không dùng chung dữ liệu, không ghi đè cài đặt hay registry, không tự cập nhật thành bản chính thức.

Bên trong vẫn là Playnite **10.66**: cùng tính năng quản lý thư viện, add-on, theme Desktop.

## Tải về

| Hệ điều hành | File |
|---|---|
| **Windows 10 / 11** | [PlaynitePersonal-windows.zip](https://github.com/toilabaothien19-web/Playnite-Personal/releases/latest/download/PlaynitePersonal-windows.zip) |
| **Linux** (thử nghiệm, chạy qua Wine) | [PlaynitePersonal-linux.tar.gz](https://github.com/toilabaothien19-web/Playnite-Personal/releases/latest/download/PlaynitePersonal-linux.tar.gz) |

Tất cả các bản: [Releases](https://github.com/toilabaothien19-web/Playnite-Personal/releases).

---

## Windows

### Cài đặt và chạy
1. Tải `PlaynitePersonal-windows.zip`.
2. **Giải nén hết** ra một thư mục bạn có quyền ghi, ví dụ `D:\Games\PlaynitePersonal`.
   - Đừng chạy thẳng từ trong file zip.
   - Không nên để trong `C:\Program Files`, vì chương trình cần ghi dữ liệu vào chính thư mục của nó.
   - Đường dẫn không được chứa ký tự `#`.
3. Chạy `Playnite.DesktopApp.exe`.
4. Nếu Windows hiện **"Windows protected your PC"** (SmartScreen): bấm **More info** → **Run anyway**. Cảnh báo này xuất hiện vì file chưa được ký số, không phải vì có virus.

### Lần chạy đầu tiên
- Trình hướng dẫn sẽ hỏi bạn muốn dùng thư viện nào (Steam, Epic, GOG...). Tích chọn để chương trình tải các tích hợp đó về (cần Internet).
- Có thể thêm tích hợp sau trong **Menu (bấm icon ở góc trên trái) → Add-ons… → Browse → Libraries**.
- Muốn thêm game thủ công hoặc game không thuộc cửa hàng nào: **Menu → Add Game**.

### Dữ liệu nằm ở đâu
Toàn bộ thư viện, cài đặt, add-on và theme nằm **ngay trong thư mục chương trình**. Muốn mang sang máy khác thì chỉ cần copy cả thư mục.

### Cập nhật lên bản mới
Bản này **không tự cập nhật**. Khi có bản mới:
1. Đóng Playnite Personal (kể cả biểu tượng ở khay hệ thống).
2. Tải zip mới, giải nén **đè lên** thư mục cũ. Dữ liệu cũ vẫn giữ nguyên.

Nên sao lưu trước: **Menu → Library → Backup Library Data**.

### Gỡ bỏ
Xoá thư mục chương trình. Nếu đã bật "Khởi động cùng Windows", hãy tắt tuỳ chọn đó trong Settings trước khi xoá, hoặc xoá file `Playnite Personal.lnk` trong `shell:startup`.

---

## Linux (thử nghiệm)

Playnite chỉ chạy được trên Windows, nên bản Linux là **chính bản Windows chạy qua [Wine](https://www.winehq.org/)**, kèm script tự cấu hình.

1. Cài `wine` và `winetricks`:
   - Ubuntu/Debian: `sudo dpkg --add-architecture i386 && sudo apt update && sudo apt install wine wine32 wine64 winetricks`
   - Fedora: `sudo dnf install wine winetricks`
   - Arch: `sudo pacman -S wine winetricks`
2. Giải nén và cài vào menu ứng dụng:
   ```bash
   mkdir -p ~/Apps
   tar -xzf PlaynitePersonal-linux.tar.gz -C ~/Apps
   cd ~/Apps/PlaynitePersonal-linux
   ./install.sh
   ```
3. Mở **Playnite Personal** từ menu ứng dụng, hoặc chạy `./playnite-personal.sh`.

Lần chạy đầu mất vài phút để cài .NET Framework 4.8 vào Wine. Dữ liệu được lưu ở `~/.local/share/playnite-personal/`. Gỡ bằng `./uninstall.sh` (thêm `--purge` để xoá cả dữ liệu).

**Giới hạn:** cửa sổ đăng nhập web của các tích hợp, tay cầm và việc chạy game Linux gốc có thể không hoạt động trong Wine. Chi tiết: [linux/README.md](linux/README.md).

---

## Câu hỏi thường gặp

**Chạy chung với Playnite chính thức được không?**
Được cài song song, dữ liệu hoàn toàn riêng. Nhưng **đừng mở cả hai cùng lúc**: Playnite chính thức có thể tưởng đã có một phiên bản khác đang chạy và tự tắt.

**Muốn chuyển thư viện từ Playnite chính thức sang?**
Đóng cả hai. Copy các thư mục `library`, `ExtensionsData`, `Themes` và file `config.json` từ `%AppData%\Playnite` (bản cài đặt) hoặc từ thư mục Playnite portable sang thư mục Playnite Personal. Sau đó mở `config.json` bằng Notepad và sửa dòng `DatabasePath` thành `"{PlayniteDir}\\library"`.

**Cài add-on/theme từ trang web Playnite như thế nào?**
Nút "Install" (link `playnite://`) trên web sẽ mở bản chính thức. Thay vào đó, hãy cài trong cửa sổ **Add-ons** của chương trình, hoặc tải file `.pext` / `.pthm` về rồi **kéo thả vào cửa sổ chính**.

**Không mở được, hoặc cửa sổ đăng nhập (Steam/Epic...) bị trắng?**
- Cài [Microsoft Visual C++ Redistributable](https://learn.microsoft.com/cpp/windows/latest-supported-vc-redist) bản **x86** mới nhất.
- Chạy `Safe Mode.bat` trong thư mục chương trình để khởi động mà không nạp add-on.
- Nếu giao diện bị nhấp nháy hoặc lỗi hiển thị: **Settings → Advanced → Performance** → bật **Disable hardware acceleration**.

**Có Fullscreen mode (giao diện cho tay cầm/TV) không?**
Không, bản này chỉ có Desktop mode.

## Báo lỗi

Mở [Issues](https://github.com/toilabaothien19-web/Playnite-Personal/issues) và đính kèm:
- Mô tả lỗi và các bước để gặp lại lỗi.
- File log `playnite.log`. Trên Windows nó nằm trong thư mục chương trình, trên Linux ở `~/.local/share/playnite-personal/data/`.
- Có thể tạo gói chẩn đoán: **Menu → About Playnite → Create diag. package**.

## Dành cho người muốn tự build

Xem [PERSONAL_BUILD.md](PERSONAL_BUILD.md): danh sách thay đổi so với Playnite gốc, cách build bằng Visual Studio hoặc GitHub Actions, cách đổi icon.

## Ghi công và giấy phép

- Dựa trên [Playnite](https://github.com/JosefNemec/Playnite) của **Josef Nemec** và các cộng tác viên. Mọi tính năng chính là công sức của họ; nếu thấy hữu ích, hãy ghé dự án gốc.
- Mã nguồn theo giấy phép **MIT**, xem [LICENSE.md](LICENSE.md).
- Đây là bản cá nhân, **không phải bản chính thức** và không được tác giả Playnite hỗ trợ. Đừng báo lỗi của bản này lên repo Playnite gốc.
