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
| **Windows 10 / 11**, hoặc **Linux qua Steam/Proton** | [PlaynitePersonal-windows.zip](https://github.com/toilabaothien19-web/Playnite-Personal/releases/latest/download/PlaynitePersonal-windows.zip) |
| **Linux** (thử nghiệm, chạy qua Proton/Wine) | [PlaynitePersonal-linux.tar.gz](https://github.com/toilabaothien19-web/Playnite-Personal/releases/latest/download/PlaynitePersonal-linux.tar.gz) |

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
4. Nếu Windows hiện **"Windows protected your PC"** (SmartScreen): bấm **More info** → **Run anyway**. Cảnh báo này xuất hiện vì file chưa được ký số, không phải vì có virus. Antivirus báo nhầm thì xem [mục antivirus](#antivirus).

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

Playnite chỉ chạy được trên Windows, nên trên Linux ta chạy **chính bản Windows** qua lớp tương thích. Có ba cách, chọn một:

| Cách | Hợp với ai |
|---|---|
| **A. Proton qua Steam** | Đã có Steam, dùng **Steam Deck**, muốn mở từ thư viện Steam/Game Mode |
| **B. Proton không cần Steam** (umu-launcher) | Muốn dùng Proton nhưng không muốn thêm vào Steam |
| **C. Wine** | Đã quen Wine, hoặc distro không có umu-launcher |

Proton là bản Wine do Valve tối ưu cho game: game Windows mở từ Playnite sẽ chạy tốt hơn. Còn giao diện Playnite thì không khác biệt nhiều giữa ba cách.

### A. Proton qua Steam (kể cả Steam Deck)
1. Tải **`PlaynitePersonal-windows.zip`** và giải nén, ví dụ vào `~/Apps/PlaynitePersonal`. Trên Steam Deck, làm các bước 1–6 trong **Desktop Mode**.
2. Steam → **Games → Add a Non-Steam Game to My Library…** → **Browse** → đổi bộ lọc sang *All Files* → chọn `Playnite.DesktopApp.exe` → **Add Selected Programs**.
3. Chuột phải vào mục vừa thêm → **Properties**:
   - Đổi tên thành `Playnite Personal`. Muốn có icon thì tải [playnite-personal.png](https://github.com/toilabaothien19-web/Playnite-Personal/raw/main/branding/linux/hicolor/256x256/apps/playnite-personal.png) rồi bấm vào ô icon để chọn file đó.
   - **Launch Options**: `%command% --forcesoftrender`
   - **Compatibility**: tick *Force the use of a specific Steam Play compatibility tool* → chọn **Proton Experimental** (hoặc **GE-Proton** cài bằng ProtonUp-Qt).
4. Bấm **Play** một lần rồi tắt. Lần này chưa chạy được vì thiếu .NET; mục đích chỉ là để Steam tạo prefix.
5. Cài **Protontricks** (Steam Deck: qua app *Discover*; distro khác: Flatpak `com.github.Matoking.protontricks` hoặc package `protontricks`).
6. Cài .NET Framework 4.8 vào prefix của Playnite. Proton không có sẵn .NET nên bước này bắt buộc.
   - Giao diện: mở Protontricks → chọn **Non-Steam shortcut: Playnite Personal** → *Select the default wineprefix* → *Install a Windows DLL or component* → tick `dotnet48` và `corefonts` → OK. Chờ cài xong.
   - Hoặc dùng dòng lệnh: chạy `protontricks -l` để xem số AppID của Playnite Personal, rồi `protontricks <AppID> -q dotnet48 corefonts`. Bản Flatpak thì thay `protontricks` bằng `flatpak run com.github.Matoking.protontricks`.
7. Bấm **Play**. Trên Steam Deck, Playnite Personal sẽ có trong thư viện ở Game Mode.

Dữ liệu (thư viện game, cài đặt) nằm trong thư mục đã giải nén ở bước 1. Nếu cài `dotnet48` bị lỗi, thử đổi sang GE-Proton, xoá prefix cũ trong `~/.steam/steam/steamapps/compatdata/<AppID>` rồi làm lại từ bước 4.

### B và C. Dùng gói Linux (Proton qua umu-launcher hoặc Wine)
1. Cài **một** trong hai:
   - **Proton không cần Steam:** cài `umu-launcher` (Arch: `sudo pacman -S umu-launcher`; Fedora/Ubuntu/Flatpak: xem [trang release của umu-launcher](https://github.com/Open-Wine-Components/umu-launcher/releases)).
   - **Wine:** `wine` + `winetricks`
     - Ubuntu/Debian: `sudo dpkg --add-architecture i386 && sudo apt update && sudo apt install wine wine32 wine64 winetricks`
     - Fedora: `sudo dnf install wine winetricks`
     - Arch: `sudo pacman -S wine winetricks`
2. Tải **`PlaynitePersonal-linux.tar.gz`**, giải nén và thêm vào menu ứng dụng:
   ```bash
   mkdir -p ~/Apps
   tar -xzf PlaynitePersonal-linux.tar.gz -C ~/Apps
   cd ~/Apps/PlaynitePersonal-linux
   ./install.sh
   ```
3. Mở **Playnite Personal** từ menu ứng dụng, hoặc chạy `./playnite-personal.sh`.

Script tự chọn: nếu có `umu-run` thì dùng **Proton**, không có thì dùng **Wine**. Muốn ép chế độ thì chạy `PLAYNITE_PERSONAL_RUNNER=proton ./playnite-personal.sh` hoặc `PLAYNITE_PERSONAL_RUNNER=wine ./playnite-personal.sh`. Với Proton, mặc định script dùng UMU-Proton (bản Proton của Valve, tự tải về). Muốn GE-Proton thì đặt thêm `PROTONPATH=GE-Proton`.

Lần chạy đầu mất vài phút để tải Proton (nếu dùng Proton) và cài .NET Framework 4.8. Dữ liệu được lưu ở `~/.local/share/playnite-personal/`. Gỡ bằng `./uninstall.sh` (thêm `--purge` để xoá cả dữ liệu).

**Giới hạn chung trên Linux:** cửa sổ đăng nhập web của các tích hợp (Steam/Epic/GOG) và tay cầm có thể không hoạt động. Playnite chỉ nhận game Windows cài trong cùng prefix, không tự nhận game Linux gốc. Chi tiết: [linux/README.md](linux/README.md).

---

## Câu hỏi thường gặp

**Chạy chung với Playnite chính thức được không?**
Được cài song song, dữ liệu hoàn toàn riêng. Nhưng **đừng mở cả hai cùng lúc**: Playnite chính thức có thể tưởng đã có một phiên bản khác đang chạy và tự tắt.

**Muốn chuyển thư viện từ Playnite chính thức sang?**
Đóng cả hai. Copy các thư mục `library`, `ExtensionsData`, `Themes` và file `config.json` từ `%AppData%\Playnite` (bản cài đặt) hoặc từ thư mục Playnite portable sang thư mục Playnite Personal. Sau đó mở `config.json` bằng Notepad và sửa dòng `DatabasePath` thành `"{PlayniteDir}\\library"`.

**Cài add-on/theme từ trang web Playnite như thế nào?**
Nút "Install" (link `playnite://`) trên web sẽ mở bản chính thức. Thay vào đó, hãy cài trong cửa sổ **Add-ons** của chương trình, hoặc tải file `.pext` / `.pthm` về rồi **kéo thả vào cửa sổ chính**.

<a name="antivirus"></a>
**Antivirus (Malwarebytes, Avast...) báo virus hoặc cách ly file?**
Đây là **báo động nhầm** (false positive). Các bản build đến **build.13** dùng file `Playnite.BrowserProcess.exe` tự biên dịch, và Malwarebytes đã bắt nhầm file này (ở build.11–13) với lý do `MachineLearning/Anomalous`, tức là AI thấy "trông bất thường", không phải mẫu virus đã biết. Toàn bộ code của file đó chỉ có [một dòng](source/Playnite.BrowserProcess/Program.cs). Nó bị nghi vì chưa ký số và là file mới, chưa có "danh tiếng".

**Từ bản build.14**, Playnite Personal không còn dùng file đó nữa. Thay vào đó là `CefSharp.BrowserSubprocess.exe` nguyên bản của thư viện CefSharp: file này giống hệt nhau trong mọi ứng dụng dùng CefSharp cùng phiên bản, và Playnite cũng dùng nó nhiều năm trước tháng 9/2026. Hãy cập nhật lên bản mới nhất.

Nếu antivirus vẫn chặn một file nào đó (ví dụ Malwarebytes):
1. **Khôi phục file:** Malwarebytes → **Detection History** → tab **Quarantine** → tick file của Playnite → **Restore**.
2. **Thêm vào ngoại lệ:** **Settings → Allow List → Add → Allow a file or folder** → chọn **cả thư mục** Playnite Personal.
3. **(Nên làm) Báo nhầm cho hãng** để họ gỡ phát hiện cho mọi người: xem [hướng dẫn của Malwarebytes](https://help.malwarebytes.com/hc/en-us/articles/360038524154-Report-a-false-positive-to-Malwarebytes-Support) (gửi qua Support hoặc mục *File Detections* trên forum), kèm mã SHA256 của file.
4. Muốn chắc file tải về đúng là file đã build: so mã SHA256 với bảng **SHA256** trong ghi chú của từng [release](https://github.com/toilabaothien19-web/Playnite-Personal/releases). Trên Windows: chạy `Get-FileHash .\CefSharp.BrowserSubprocess.exe` trong PowerShell.

Nếu file web view bị cách ly, các cửa sổ web (đăng nhập Steam/Epic/GOG, tìm ảnh...) sẽ không mở được.

**Không mở được hoặc bị crash khi khởi động?**
- Nếu lần trước Playnite bị tắt giữa chừng lúc khởi động, lần sau nó sẽ hỏi có muốn vào **safe mode** không (tắt toàn bộ add-on và theme bên ngoài). Chọn **Yes**: nếu chạy được thì lỗi nằm ở một add-on hoặc theme nào đó, gỡ dần để tìm. Cũng có thể chạy tay `Safe Mode.bat` trong thư mục chương trình.
- Antivirus có thể đã cách ly một file của Playnite: xem [mục antivirus](#antivirus) ở trên.
- Cài [Microsoft Visual C++ Redistributable](https://learn.microsoft.com/cpp/windows/latest-supported-vc-redist) bản **x86** mới nhất. Kiểm tra Windows Update đã cập nhật .NET Framework 4.8.
- Các bản Windows "độ" (Tiny, Atlas, bản cắt gọt) thường thiếu thành phần hệ thống, Playnite có thể không chạy được trên đó.

**Giao diện giật, lag, nhấp nháy, chữ mờ?**
Làm lần lượt theo thứ tự dưới đây (nguyên nhân hay gặp nhất ở trên). Sau mỗi bước, khởi động lại Playnite rồi thử lại.

1. **Overlay chen vào Playnite** (ảnh hưởng nhiều nhất). Bản này tự phát hiện RivaTuner/MSI Afterburner, Discord overlay, NVIDIA overlay và OBS Game Capture: khoảng 15 giây sau khi mở, nếu thấy, nó hiện thông báo ở biểu tượng chuông. Bấm vào để xem chi tiết.
   - **RivaTuner / MSI Afterburner / EVGA Precision:** thêm `Playnite.DesktopApp.exe` và `CefSharp.BrowserSubprocess.exe` vào RivaTuner, đặt *Application detection level* = **None**.
   - **NVIDIA App (ShadowPlay, Instant Replay):** NVIDIA không cho loại trừ riêng từng ứng dụng. Nếu Playnite không giật thì cứ bấm *Don't Show Again*. Nếu giật: tắt Instant Replay khi dùng Playnite (**Alt+Shift+F10**), hoặc tắt hẳn **NVIDIA Overlay** trong cài đặt NVIDIA App.
   - **Discord:** tắt in-game overlay cho Playnite (Settings → Game Overlay).
   - **OBS:** quay Playnite bằng **Window Capture**, không dùng Game Capture.
   - **Nahimic** (hay đi kèm mainboard/laptop MSI, Dell, Lenovo...): Playnite tự cảnh báo khi phát hiện. Tắt service Nahimic hoặc gỡ.
2. **Hardware acceleration:** **Settings → Advanced → Performance → Disable hardware acceleration**. Nên thử cả hai trạng thái: trên máy có overlay hoặc driver lỗi, tắt đi sẽ hết giật; trên máy bình thường, bật thì cuộn mượt hơn.
3. **Màn hình G-Sync/FreeSync (VRR):** NVIDIA Control Panel → *Manage 3D Settings* → *Program Settings* → thêm `Playnite.DesktopApp.exe` → **Monitor Technology = Fixed Refresh**. Với AMD, tắt FreeSync cho Playnite trong AMD Software.
4. **Theme nặng:** chuyển về theme mặc định để thử: **Settings → Appearance → General → Theme → Default**.
5. **Add-on nặng hoặc lỗi:** **giữ phím Shift khi mở Playnite Personal** để vào **Safe Mode** (tắt hết add-on và theme bên ngoài; có thông báo nhắc đang ở Safe Mode). Cũng vào được qua **Menu → Help → Restart in Safe Mode**. Nếu ở Safe Mode hết lag, vào **Add-ons… → Installed** tắt dần từng add-on để tìm thủ phạm.
6. **Thư viện lớn, nhiều ảnh:**
   - **Settings → Advanced → Performance:** bật **Asynchronous image loading**; ở **Image rendering scaler**, chọn mức nhẹ hơn nếu cuộn chậm.
   - **Settings → Appearance → General:** tắt **Use game background image as window background**, **Blur background** và **Animate background image transitions**. Nhất là trên GPU tích hợp.
   - Không cần ảnh quá lớn: cover 600×900 là đủ.
7. **Windows scaling 125–150% / màn hình DPI cao:** thử tạm về 100% để kiểm tra. Nếu hết lag thì nguyên nhân là scaling, giữ mức scale thấp nhất mà bạn vẫn đọc thoải mái.
8. **.NET và driver:** cập nhật Windows Update (gồm .NET Framework 4.8) và driver GPU mới nhất.
9. **Antivirus quét liên tục** (Avast, AVG, Malwarebytes...): thêm thư mục Playnite Personal vào danh sách ngoại lệ.

**Thư viện (Steam/Epic/GOG...) bắt đăng nhập lại?**
Phiên đăng nhập được lưu trong cache web của Playnite (thư mục `browsercache`) và được mã hoá theo tài khoản Windows. Vì vậy cần đăng nhập lại khi: dùng **Settings → Advanced → Clear web cache**, chép thư mục Playnite sang máy hoặc user Windows khác, hoặc chạy lần đầu một bản Playnite mới. Không có cách nào giữ được phiên trong những trường hợp đó.

**Ảnh bìa/ảnh nền bị mờ, độ phân giải thấp?**
Đây là giới hạn của nguồn metadata, không phải lỗi. Cách cải thiện:
- Cài add-on metadata **SteamGridDB** (Add-ons… → Browse → Metadata sources, tìm "SteamGridDB"), rồi trong **Settings → Metadata** đặt nó ưu tiên cho Cover và Background.
- Hoặc chuột phải game → **Edit** → mục ảnh → chọn ảnh khác. Kích thước nên dùng: cover **600×900**, background **1920×1080**.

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
