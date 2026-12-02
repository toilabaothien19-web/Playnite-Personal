"""Generate every app icon of Playnite Personal from branding/icon-source.png.

Usage (repo root):  python3 branding/make-icons.py
Requires Pillow. The source PNG is used exactly as provided (its transparency is kept,
nothing is removed or recoloured). It is only resized; at very small sizes (<= ~40 px) the
dark strokes are drawn slightly thicker on top so the drawing stays readable.

Outputs (all the same artwork)
  source/Playnite.DesktopApp/Themes/Desktop/Default/Images/
      applogo.ico        exe / window / tray icon
      applogo_black.ico  tray "Bright" option
      applogo_white.ico  tray "Dark" option
      applogo.png        logo in main menu button, sidebar, About window
      applogo_dark.png   default game icon placeholder
  source/Playnite.BrowserProcess/app.ico
  branding/linux/hicolor/<size>x<size>/apps/playnite-personal.png
"""
import math
import os
import sys
from PIL import Image, ImageFilter

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
SRC = os.path.join(ROOT, "branding", "icon-source.png")
IMAGES = os.path.join(ROOT, "source", "Playnite.DesktopApp", "Themes", "Desktop", "Default", "Images")
BROWSER_ICO = os.path.join(ROOT, "source", "Playnite.BrowserProcess", "app.ico")
LINUX_DIR = os.path.join(ROOT, "branding", "linux", "hicolor")

ICO_SIZES = [16, 20, 24, 32, 40, 48, 64, 96, 128, 256]
LINUX_SIZES = [16, 24, 32, 48, 64, 128, 256, 512]
MIN_LINE_PX = 1.4  # keep strokes readable on tiny icons


def load_masks():
    src = Image.open(SRC).convert("RGBA")
    if src.width != src.height:
        side = max(src.size)
        canvas = Image.new("RGBA", (side, side), (0, 0, 0, 0))
        canvas.paste(src, ((side - src.width) // 2, (side - src.height) // 2))
        src = canvas

    # Mask of the dark strokes, only used to thicken them on tiny sizes.
    lines = Image.new("L", src.size, 0)
    lp, sp = lines.load(), src.load()
    for y in range(src.height):
        for x in range(src.width):
            r, g, b, a = sp[x, y]
            if a >= 128 and (r + g + b) / 3 < 128:
                lp[x, y] = 255
    return src, lines


def stroke_width(lines):
    """Estimate the stroke width (px) of the drawing by scanning horizontal runs."""
    px = lines.load()
    runs = []
    for y in range(0, lines.height, max(1, lines.height // 200)):
        run = 0
        for x in range(lines.width):
            if px[x, y]:
                run += 1
            elif run:
                runs.append(run)
                run = 0
    runs.sort()
    return runs[len(runs) // 4] if runs else 1  # lower quartile ~ true stroke width


def scaled_mask(mask, size, base, stroke, thicken):
    """Downscale a mask; optionally thicken strokes so they stay >= MIN_LINE_PX wide."""
    if not thicken:
        return mask.resize((size, size), Image.LANCZOS)
    factor = 8
    mid = mask.resize((size * factor, size * factor), Image.LANCZOS)
    width_mid = stroke * size * factor / base
    grow = MIN_LINE_PX * factor - width_mid
    if grow > 0:
        radius = math.ceil(grow / 2)
        mid = mid.filter(ImageFilter.MaxFilter(2 * radius + 1))
    return mid.resize((size, size), Image.LANCZOS)


def resize_rgba(img, size):
    """High quality resize that keeps transparent edges clean (premultiplied alpha)."""
    return img.convert("RGBa").resize((size, size), Image.LANCZOS).convert("RGBA")


def render(size, base, src, lines, stroke):
    img = resize_rgba(src, size)
    if stroke * size / base < MIN_LINE_PX:
        line_mask = scaled_mask(lines, size, base, stroke, True)
        img.paste(Image.new("RGBA", (size, size), (0, 0, 0, 255)), (0, 0), line_mask)
    return img


def save_ico(path, frames):
    frames = sorted(frames, key=lambda f: f.width, reverse=True)
    frames[0].save(path, format="ICO", sizes=[(f.width, f.height) for f in frames], append_images=frames[1:])
    print("wrote", os.path.relpath(path, ROOT), [f.width for f in sorted(frames, key=lambda f: f.width)])


def main():
    src, lines = load_masks()
    base = src.width
    stroke = stroke_width(lines)
    print(f"source {base}x{base}, stroke ~{stroke}px")

    def frames(sizes):
        return [render(s, base, src, lines, stroke) for s in sizes]

    for name in ("applogo.ico", "applogo_black.ico", "applogo_white.ico"):
        save_ico(os.path.join(IMAGES, name), frames(ICO_SIZES))
    save_ico(BROWSER_ICO, frames(ICO_SIZES))

    for name in ("applogo.png", "applogo_dark.png"):
        render(256, base, src, lines, stroke).save(os.path.join(IMAGES, name))
    print("wrote applogo.png, applogo_dark.png")

    for s in LINUX_SIZES:
        out_dir = os.path.join(LINUX_DIR, f"{s}x{s}", "apps")
        os.makedirs(out_dir, exist_ok=True)
        render(s, base, src, lines, stroke).save(os.path.join(out_dir, "playnite-personal.png"))
    print("wrote linux hicolor icons", LINUX_SIZES)


if __name__ == "__main__":
    sys.exit(main())
