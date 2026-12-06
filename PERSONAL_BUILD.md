# Playnite Personal (Desktop-only)

Bản cá nhân hoá dựa trên Playnite 10.66 (commit `4673c9e`). Chỉ có Desktop mode, không splash screen, không nút donate, không tự cập nhật, và tách biệt hoàn toàn khỏi bản Playnite chính thức.

Mọi chỗ sửa trong code đều có comment `[Personal build]` để dễ tìm khi merge với upstream:

```
git grep -n "Personal build"
```

## Các thay đổi

### 1. Tắt splash screen
- `Playnite.DesktopApp.csproj`: bỏ item `<SplashScreen Include="SplashScreen.png" />`.
- `SplashScreen.png`: đã xoá.
- `ProgramEntry.cs`: bỏ đoạn tạo/hiển thị `SplashScreen`.
- `DesktopApplication.cs`: bỏ field `splashScreen`, constructor không còn nhận tham số splash.

### 2. Xoá Patreon / Ko-fi
- `Playnite/UrlConstants.cs`: xoá hằng `Patreon`, `Kofi`.
- `Controls/Menus/MainMenu.cs`: xoá 2 mục "Support on Patreon" / "Support on Ko-fi" trong menu chính.
  (Ở bản Desktop không có `OpenPatreonCommand` / `OpenKofiCommand`, hai command đó chỉ có trong FullscreenApp, project này đã bị bỏ khỏi build.)
- `Windows/AboutWindow.xaml` + `ViewModels/AboutViewModel.cs`: xoá tab "Special thanks" (thông điệp Patreon + danh sách patron tải từ server).
- `Playnite/Services/ServicesClient.cs`: xoá `GetPatrons()`.
- `Themes/Desktop/Default/Images/patreon.png`, `kofi.png`: đã xoá.
- `.github/FUNDING.yml` (nút Sponsor trên GitHub): đã xoá.

### 3. Icon ứng dụng
- Icon riêng đã được áp dụng. Ảnh gốc nằm ở `branding/icon-source.png` (PNG nền trong suốt, giữ nguyên như bạn gửi).
- `branding/make-icons.py` tạo mọi icon từ ảnh gốc: chỉ thu nhỏ, không tách nền hay đổi màu. Riêng các cỡ rất nhỏ (≤ 40 px), nét đen được vẽ dày thêm một chút để còn nhìn rõ.

  | File | Dùng cho |
  |---|---|
  | `Themes/Desktop/Default/Images/applogo.ico` | Icon .exe, cửa sổ chính, tray (10 cỡ, 16–256 px) |
  | `applogo_black.ico`, `applogo_white.ico` | Hai tuỳ chọn tray icon khác trong Settings (cùng hình) |
  | `applogo.png`, `applogo_dark.png` | Logo menu chính, sidebar, About; icon mặc định cho game chưa có icon |
  | `Playnite.BrowserProcess/app.ico` | (không dùng từ build.14, project không còn được build) |
  | `branding/linux/hicolor/*/apps/playnite-personal.png` | Icon menu ứng dụng trên Linux (16–512 px) |

- Đổi icon lần sau: thay `branding/icon-source.png` rồi chạy `python3 branding/make-icons.py` (cần Pillow), commit và push.
- `PersonalAppIcon` trong `Playnite.DesktopApp.csproj` vẫn trỏ tới `applogo.ico`.

### 4. Tắt Fullscreen mode
- `Playnite.slnx`: bỏ `Playnite.FullscreenApp` và `Playnite.FullscreenApp.Tests` (tương đương "unload" trong Visual Studio). Source của FullscreenApp vẫn để nguyên trên đĩa vì Toolbox tham chiếu vài file XAML của nó, nhưng project này **không còn biên dịch được** (do đã xoá `UrlConstants.Patreon/Kofi`).
- `build/build.xml`, `build/build.ps1`: bỏ bước build và hash `Playnite.FullscreenApp`.
- Menu chính, menu tray: xoá "Switch to Fullscreen Mode".
- `MainWindow.xaml`: xoá key binding F11. `DesktopAppViewModel_Commands.cs`: xoá `OpenFullScreenCommand`.
- `DesktopAppViewModel.cs`: xoá `SwitchToFullscreenMode()`, mục chuyển chế độ trong ô tìm kiếm, và xử lý "nút Guide của tay cầm chuyển sang Fullscreen".
- `DesktopApplication.SwitchAppMode()`: mọi yêu cầu chuyển sang Fullscreen (từ dòng lệnh `--startfullscreen` hoặc từ instance khác) chỉ đưa cửa sổ Desktop lên.
- `PlayniteApplication.cs`: không bao giờ khởi động lại vào `Playnite.FullscreenApp.exe` (bỏ qua setting "Launch in Fullscreen Mode" và tham số `--startfullscreen`).
- Settings: xoá checkbox "Launch in Fullscreen Mode", "Guide button switches to Fullscreen mode", ô chọn theme Fullscreen, và thông báo về setting Fullscreen.
- Cửa sổ Add-ons: ẩn mục theme Fullscreen (Installed / Browse).
- `GamesEditor.cs`: xoá task "Switch to Fullscreen Mode" trong jump list ở taskbar.
- `Diagnostic.cs`: không băm `Playnite.FullscreenApp.exe` nữa (file không tồn tại sẽ làm hỏng gói chẩn đoán).

### 5. Đổi tên và tách khỏi bản chính thức
- `Playnite.DesktopApp.csproj`: property `PersonalProductName` = `Playnite Personal` → `AssemblyTitle`, `Product` (= `AssemblyProduct`), `Description`. **Đổi tên chỉ cần sửa một chỗ này**; lúc chạy, `PersonalBuild.ProductName` đọc lại giá trị từ `AssemblyProduct` của file .exe (tiêu đề cửa sổ/taskbar, tooltip tray, cửa sổ About, tên shortcut khởi động cùng Windows).
- File mới `Playnite/PersonalBuild.cs` gom các tên riêng:

  | Thứ | Bản chính thức | Bản cá nhân |
  |---|---|---|
  | Mutex phát hiện instance | `PlayniteInstaceMutex` | `PlaynitePersonalInstanceMutex` |
  | Named pipe nhận lệnh | `net.pipe://localhost/PlaynitePipe` (từ Common.config) | `net.pipe://localhost/PlaynitePersonalPipe` (hardcode) |
  | Thư mục %AppData% / %TEMP% | `Playnite` | `PlaynitePersonal` |
  | Shortcut trong Startup | `Playnite.lnk` | `Playnite Personal.lnk` |

- `PlayniteApplication.IsProcessPlayniteProcess()`: chỉ tính các process chạy từ đúng file .exe của bản này, nên Playnite chính thức đang chạy không làm bản cá nhân tự thoát hay chờ.
- Không đăng ký URI `playnite://` và liên kết file `.pext` / `.pthm` vào registry (HKCU\Software\Classes) nữa, để không giành quyền của bản chính thức.
- Shortcut game ngoài Desktop giờ là file `.lnk` gọi thẳng `Playnite.DesktopApp.exe --start <id>` của bản này (trước là `.url` dùng `playnite://`).
- `Updater.cs`: tắt cập nhật chương trình (updater chính thức sẽ tải installer chính thức và cài đè lên thư mục của bản này). Cập nhật add-on không bị ảnh hưởng.
- Bản build ra là **portable** (không có `unins000.exe`), nên toàn bộ dữ liệu (library, config, cache, extensions) nằm ngay trong thư mục chương trình.

### Lỗi của Playnite gốc đã sửa trong bản này
| Issue gốc | Lỗi | Sửa |
|---|---|---|
| [#4375](https://github.com/JosefNemec/Playnite/issues/4375) | Mô tả dài hơn 10.000 ký tự hiển thị lỗi/trống | `Playnite/Controls/HtmlTextView.cs`: khi tải từng phần ("Load more"), chỗ cắt không còn rơi vào giữa thẻ HTML, mã `&...;` hay emoji. Ưu tiên cắt sau `</p>`, `<br>`, `</li>`... |
| (liên quan #4375) | Mô tả là cả một tài liệu `<html>` hiển thị trống khi theme không có `DescriptionView.html`; tắt "tải mô tả từng phần" không áp dụng cho game đang chọn | Cùng file trên |
| [#4275](https://github.com/JosefNemec/Playnite/issues/4275) | Mở game bằng shortcut không chạy game nếu lúc đó đến giờ sao lưu tự động | `PlayniteApplication.cs`: sau khi sao lưu, khởi động lại vẫn giữ `--start`, `--uridata`, `--installext`... |
| (bản cá nhân) | Tiếng Việt: "Các thư viện" và 5 chuỗi khác hiện ô vuông thay cho chữ có dấu, vì bản dịch dùng ký tự tách rời (ví dụ "ê" + U+0323) | `vi_VN.xaml` chuyển sang dạng dựng sẵn (NFC); `Localization.cs` chuẩn hoá NFC mọi chuỗi khi nạp ngôn ngữ, kể cả của add-on |
| (bản gốc) | File dịch của add-on có dòng chưa dịch (để trống) làm cả file dịch không nạp được, vì xoá phần tử trong lúc duyệt danh sách | `Localization.cs`: chép danh sách khoá trước khi xoá |
| (bản cá nhân) | `--forcesoftrender` bị mất sau khi Playnite tự khởi động lại (đổi cài đặt, sao lưu) | `DesktopApplication.Restart()` giữ lại cờ này. Quan trọng cho bản Linux/Proton |

### Tính năng thêm
- **Giữ Shift khi mở → Safe Mode** (`PlayniteApplication.cs`, `Native/User32.cs`). Có thông báo nhắc khi đang ở Safe Mode.
- **Phát hiện overlay chen vào Playnite** (`OverlayDetector.cs`): RivaTuner/Afterburner (`RTSSHooks`), Discord (`DiscordHook`), NVIDIA (`nvspcap`), OBS Game Capture (`graphics-hook`). Kiểm tra 15 giây sau khi mở, báo trong thông báo; có "Don't show again" (setting `ShowOverlayHookWarning`). Steam overlay không bị báo vì là bình thường khi chạy qua Steam/Proton.

### Tối ưu hiệu năng
| Thay đổi | File | Tác dụng |
|---|---|---|
| Ảnh nền cửa sổ bị blur (mặc định bán kính 60, chất lượng cao) được **vẽ sẵn một lần** vào ảnh nhỏ (≤ 960 px), thay vì hiệu ứng `BlurEffect` sống phủ cả cửa sổ. Ảnh nền được giải mã ở 1/2–1/4 độ phân giải màn hình khi blur mạnh. Bán kính < 15 giữ cách cũ. | `Playnite/Controls/FadeImage.xaml.cs` | Không còn tính blur toàn cửa sổ ở mỗi khung hình của hiệu ứng chuyển ảnh, và ở mọi khung hình khi tắt Hardware Acceleration (vẽ bằng CPU). Ít RAM hơn cho ảnh nền |
| Bỏ `GC.Collect()` chặn luồng giao diện sau mỗi lần đổi ảnh nền (thay bằng GC không chặn) | như trên | Hết khựng khi chuyển nhanh giữa các game |
| Bỏ hiệu ứng chuyển ảnh thừa khi đổi game nhanh hơn tốc độ tải ảnh | như trên | Ít animation chồng nhau |
| Khi cửa sổ bị ẩn xuống khay hoặc thu nhỏ quá 5 giây (thường là lúc đang chơi game): nén heap .NET (gồm LOH chứa ảnh) và trả RAM cho hệ thống (`EmptyWorkingSet`) | `Playnite/Common/MemoryTrimmer.cs`, `DesktopAppViewModel.cs` | Game có thêm RAM. Mở lại Playnite có thể chậm một chút ở lần đầu |
| Vòng đọc tay cầm (khi bật Controller support) chạy 4 lần/giây thay vì 60 khi Playnite không phải cửa sổ đang dùng | `DesktopApplication.cs` | Giảm CPU nền khi đang chơi game |

### Giảm báo động nhầm của antivirus
- **Từ build.14: dùng lại `CefSharp.BrowserSubprocess.exe` nguyên bản** làm tiến trình web view (`PlaynitePaths.BrowserProcessExecutablePath`, `crash_reporter.cfg`), không build `Playnite.BrowserProcess` nữa (bỏ khỏi `Playnite.slnx`, `build.xml`, `build-personal.xml`). Lý do: Malwarebytes bắt nhầm `Playnite.BrowserProcess.exe` tự biên dịch (`MachineLearning/Anomalous`), kể cả khi đã thêm thông tin phiên bản và build deterministic. File CefSharp nguyên bản giống hệt nhau trong mọi app dùng CefSharp 156.0.300, và Playnite gốc đã dùng nó trước commit `056de15a` (09/2026).
  - Đánh đổi: tiến trình web view không còn manifest riêng của Playnite (DPI PerMonitorV2, đường dẫn dài, LargeAddressAware) và hiện tên `CefSharp.BrowserSubprocess` trong Task Manager.
- `Playnite.DesktopApp.csproj`: thêm Company/Copyright/Version.
- Release notes kèm bảng SHA256 của `Playnite.DesktopApp.exe`, `CefSharp.BrowserSubprocess.exe` và hai file tải về.
- Cách triệt để là ký số (code signing), nhưng cần chứng chỉ trả phí và xác minh danh tính nên chưa làm.

### 6. Giao diện
Không có yêu cầu UI cụ thể nên theme `Themes/Desktop/Default/` giữ nguyên, chỉ bỏ những phần đã nêu ở trên.

## Build (Windows)

### Yêu cầu
- Windows 10/11.
- Visual Studio 2026 hoặc 2022 (17.8 trở lên) với workload **.NET desktop development** và **.NET Framework 4.6.2 targeting pack** (project dùng `net462`, WPF, C# 12).
- Internet để restore NuGet (có feed riêng `https://nuget.playnite.link`, đã khai báo trong `source/nuget.config`).

### Cách 1: script (khuyến nghị)
Mở PowerShell trong thư mục `build`:

```powershell
# Release, xuất ra build\PlaynitePersonal
.\build-personal.ps1

# Kèm icon mới, chép extension tích hợp sẵn + Common.config từ bản chính thức, và nén zip
.\build-personal.ps1 -IconPath D:\branding\app.ico `
                     -OfficialPlaynitePath "$env:LOCALAPPDATA\Playnite" `
                     -Package
```

Nếu PowerShell chặn script: `powershell -ExecutionPolicy Bypass -File .\build-personal.ps1`

Kết quả: `build\PlaynitePersonal\Playnite.DesktopApp.exe` (portable, chạy được ngay) và `build\PlaynitePersonal.zip` nếu có `-Package`.

### Cách 2: GitHub Actions (không cần cài gì)
Mỗi lần push lên nhánh `main`, workflow `.github/workflows/build-personal.yml` build trên máy Windows của GitHub. Nó tự tải gói portable chính thức cùng phiên bản (`<version>.7z`) để lấy `Common.config`, rồi đưa kết quả lên mục **Artifacts** của lần chạy, đóng gói bản Linux, và tạo một **Release** mới (`v<phiên bản>-build.<số>`) chứa `PlaynitePersonal-windows.zip` + `PlaynitePersonal-linux.tar.gz`. Link `releases/latest/download/...` trong README luôn trỏ tới bản mới nhất. Có thể chạy tay bằng nút **Run workflow**. Repo private tốn phút Actions (máy Windows tính x2), mỗi lần build khoảng 10–15 phút.

### Cách 3: Visual Studio
Mở `source\Playnite.slnx`, chọn cấu hình `Release` (hoặc `Debug`) và platform `x86`, đặt `Playnite.DesktopApp` làm startup project, rồi Build. Khi chạy từ VS, các cửa sổ web (đăng nhập thư viện...) cần `CefSharp.BrowserSubprocess.exe` (thư viện CefSharp tự chép vào thư mục output); script ở cách 1 đã tự gom tất cả vào một thư mục.


## Bản Linux

Playnite là ứng dụng WPF/.NET Framework, chỉ chạy được trên Windows, nên không có bản Linux gốc. Workflow tạo thêm `PlaynitePersonal-linux-<số>`: một file `PlaynitePersonal-linux.tar.gz` chứa bản Windows giống hệt, script chạy qua Wine (tự cài .NET Framework 4.8 bằng winetricks ở lần đầu), `install.sh` để thêm vào menu ứng dụng với icon riêng, và `uninstall.sh`. Hướng dẫn chi tiết và giới hạn: [linux/README.md](linux/README.md).

## Lưu ý quan trọng

1. **Library integrations (Steam, Epic, GOG...) không nằm trong repo này, và cũng không có sẵn trong gói chính thức.** Từ Playnite 10, chúng được tải qua mạng ở trình hướng dẫn lần chạy đầu hoặc trong cửa sổ Add-ons. Việc này cần `Common.config` chính thức (`ServicesUrl = https://api.playnite.link/api`, `OfflineMode = False`). Workflow GitHub Actions tự lấy file này từ gói portable chính thức (`10.66.7z`). Khi build trên máy, dùng `-OfficialPlaynitePath` trỏ tới thư mục Playnite chính thức.
2. **Nếu thiếu Common.config chính thức**, bản build dùng file dev trong repo (`OfflineMode=True`, URL localhost). Khi đó trình duyệt Add-ons và kiểm tra cập nhật add-on bị tắt, mục "Check for updates" bị ẩn. Pipe đã hardcode nên chép file này sang không làm hai bản dính vào nhau.
3. **Cài add-on**: link `playnite://` trên trang add-on sẽ mở bản chính thức (hoặc không mở gì). Với bản cá nhân, cài qua cửa sổ Add-ons hoặc **kéo thả file `.pext` / `.pthm` vào cửa sổ chính**.
4. **Chạy song song với bản chính thức**: bản cá nhân bỏ qua bản chính thức. Nhưng bản chính thức (không sửa được) vẫn coi mọi process tên `Playnite.DesktopApp` là "Playnite khác đang chạy", nên nếu mở bản chính thức trong khi bản cá nhân đang chạy, nó có thể tự thoát. Tránh chạy cả hai cùng lúc. (Muốn khắc phục hẳn thì phải đổi tên file .exe; việc đó đụng tới nhiều đường dẫn cứng và theme tuỳ chỉnh nên chưa làm.)
5. **Chuyển dữ liệu từ bản chính thức (tuỳ chọn)**: đóng cả hai bản, chép `library`, `config.json`, `ExtensionsData`, `Themes` từ `%AppData%\Playnite` vào thư mục bản cá nhân, sau đó mở `config.json` và đổi `DatabasePath` thành `"{PlayniteDir}\\library"`.
6. Build Release bật `TreatWarningsAsErrors` (theo `source/Directory.Build.props`).
