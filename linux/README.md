# Playnite Personal cho Linux (chạy qua Wine)

Playnite viết bằng WPF/.NET Framework nên chỉ chạy trên Windows, không có bản Linux gốc. Gói này là **bản Windows giống hệt**, kèm script tự chuẩn bị Wine (cài .NET Framework 4.8) và tạo mục trong menu ứng dụng với icon riêng.

## Cần cài trước
- `wine` (9.0 trở lên, khuyến nghị 10/11) và `winetricks` bản mới. Nếu winetricks của distro cũ quá và cài `dotnet48` bị lỗi, chạy `sudo winetricks --self-update`.
  - Debian/Ubuntu: `sudo dpkg --add-architecture i386 && sudo apt update && sudo apt install wine wine32 wine64 winetricks`
  - Fedora: `sudo dnf install wine winetricks`
  - Arch: `sudo pacman -S wine winetricks`
- `notify-send` (tuỳ chọn, để hiện thông báo lỗi).

## Cài đặt
```bash
tar -xzf PlaynitePersonal-linux.tar.gz -C ~/Apps     # hoặc thư mục bạn muốn, đừng di chuyển sau khi cài
cd ~/Apps/PlaynitePersonal-linux
./install.sh                                          # thêm "Playnite Personal" vào menu ứng dụng
./playnite-personal.sh                                # hoặc mở từ menu
```
**Lần chạy đầu** mất vài phút: script tạo Wine prefix và cài `corefonts`, `dotnet48`. Có thể hiện cửa sổ cài đặt, cứ để nó chạy.

## Dữ liệu nằm ở đâu
| Thứ | Đường dẫn |
|---|---|
| Wine prefix | `~/.local/share/playnite-personal/prefix` |
| Thư viện game, cài đặt, add-on, theme | `~/.local/share/playnite-personal/data` |

Vì dữ liệu nằm ngoài thư mục chương trình, **cập nhật** chỉ cần giải nén bản mới đè lên (hoặc thay thư mục `app/`).

Biến môi trường tuỳ chọn: `PLAYNITE_PERSONAL_PREFIX`, `PLAYNITE_PERSONAL_DATA`, `PLAYNITE_PERSONAL_HWRENDER=1` (tắt chế độ vẽ bằng phần mềm; mặc định bật `--forcesoftrender` vì Wine hay lỗi hiển thị WPF khi dùng GPU).

## Gỡ
```bash
./uninstall.sh            # chỉ gỡ mục menu + icon
./uninstall.sh --purge    # gỡ luôn Wine prefix và TOÀN BỘ dữ liệu (hỏi xác nhận)
```

## Giới hạn (đọc trước khi dùng)
- Chạy qua Wine nên **không đảm bảo mọi thứ hoạt động**. Giao diện chính thường ổn, nhưng cửa sổ web (đăng nhập Steam/Epic/GOG trong add-on), tay cầm, thông báo hệ thống có thể lỗi.
- Playnite trong Wine chỉ "thấy" ổ đĩa và chương trình Windows trong prefix của nó. Game Windows cài trong prefix này chạy được. Game Linux gốc hoặc game trong Steam/Lutris/Heroic bản Linux thì Playnite không tự nhận và khó khởi chạy trực tiếp.
- Bản này chưa được chạy thử trên máy Linux thật; nếu gặp lỗi, chạy `./playnite-personal.sh` trong terminal với `WINEDEBUG=err+all` và gửi log.
