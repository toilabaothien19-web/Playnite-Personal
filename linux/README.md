# Playnite Personal cho Linux (Proton hoặc Wine)

Playnite viết bằng WPF/.NET Framework nên chỉ chạy trên Windows, không có bản Linux gốc. Gói này là **bản Windows giống hệt**, kèm script tự chuẩn bị môi trường (cài .NET Framework 4.8) và tạo mục trong menu ứng dụng với icon riêng.

Muốn chạy bằng **Steam (Proton)** hoặc trên **Steam Deck**: xem mục "A. Proton qua Steam" trong [README chính](../README.md).

## Cần cài trước (một trong hai)
- **Proton không cần Steam:** `umu-launcher` (lệnh `umu-run`). Lần đầu, nó tự tải Proton và Steam Runtime.
  - Arch: `sudo pacman -S umu-launcher`. Distro khác: https://github.com/Open-Wine-Components/umu-launcher/releases
- **Wine:** `wine` (9.0 trở lên) và `winetricks` bản mới. Nếu cài `dotnet48` lỗi, chạy `sudo winetricks --self-update`.
  - Debian/Ubuntu: `sudo dpkg --add-architecture i386 && sudo apt update && sudo apt install wine wine32 wine64 winetricks`
  - Fedora: `sudo dnf install wine winetricks`
  - Arch: `sudo pacman -S wine winetricks`

## Cài đặt
```bash
tar -xzf PlaynitePersonal-linux.tar.gz -C ~/Apps     # đừng di chuyển thư mục sau khi cài
cd ~/Apps/PlaynitePersonal-linux
./install.sh                                          # thêm "Playnite Personal" vào menu ứng dụng
./playnite-personal.sh                                # hoặc mở từ menu
```
**Lần chạy đầu** mất vài phút: script tạo prefix và cài `corefonts`, `dotnet48`. Có thể hiện cửa sổ cài đặt, cứ để nó chạy.

## Chọn Proton hay Wine
Mặc định (`auto`): có `umu-run` thì dùng **Proton**, không có thì dùng **Wine**.

| Biến môi trường | Ý nghĩa |
|---|---|
| `PLAYNITE_PERSONAL_RUNNER=proton` / `wine` | Ép dùng Proton hoặc Wine |
| `PROTONPATH=GE-Proton` | Dùng GE-Proton mới nhất thay cho UMU-Proton (mặc định). Cũng có thể đặt đường dẫn tới một thư mục Proton, ví dụ `~/.steam/steam/steamapps/common/Proton - Experimental` |
| `PLAYNITE_PERSONAL_HWRENDER=1` | Tắt `--forcesoftrender` (mặc định bật, vì WPF hay lỗi hiển thị khi dùng GPU qua Wine/Proton) |
| `PLAYNITE_PERSONAL_PREFIX`, `PLAYNITE_PERSONAL_DATA` | Đổi chỗ lưu prefix / dữ liệu |

Muốn chế độ đã chọn áp dụng cả khi mở từ menu: sửa dòng `Exec=` trong `~/.local/share/applications/playnite-personal.desktop` thành `Exec=env PLAYNITE_PERSONAL_RUNNER=proton "/đường/dẫn/playnite-personal.sh"`.

## Dữ liệu nằm ở đâu
| Thứ | Đường dẫn |
|---|---|
| Prefix Proton | `~/.local/share/playnite-personal/prefix-proton` |
| Prefix Wine | `~/.local/share/playnite-personal/prefix` |
| Thư viện game, cài đặt, add-on, theme (dùng chung cho cả hai) | `~/.local/share/playnite-personal/data` |

Vì dữ liệu nằm ngoài thư mục chương trình, **cập nhật** chỉ cần giải nén bản mới đè lên.

## Gỡ
```bash
./uninstall.sh            # chỉ gỡ mục menu + icon
./uninstall.sh --purge    # gỡ luôn prefix và TOÀN BỘ dữ liệu (hỏi xác nhận)
```

## Giới hạn (đọc trước khi dùng)
- Chạy qua lớp tương thích nên **không đảm bảo mọi thứ hoạt động**. Giao diện chính thường ổn, nhưng cửa sổ web (đăng nhập Steam/Epic/GOG trong add-on), tay cầm, thông báo hệ thống có thể lỗi.
- Playnite chỉ "thấy" ổ đĩa và chương trình Windows trong prefix của nó. Game Windows cài trong prefix này chạy được, và chạy bằng Proton nếu bạn chọn Proton. Game Linux gốc hoặc game của Steam/Lutris/Heroic bản Linux thì Playnite không tự nhận.
- Bản này chưa được chạy thử trên máy Linux thật. Nếu gặp lỗi, chạy `./playnite-personal.sh` trong terminal, thêm `UMU_LOG=debug` (Proton) hoặc `WINEDEBUG=err+all` (Wine), rồi gửi log.
