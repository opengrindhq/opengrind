#!/usr/bin/env python3
"""Makes the package's logos (windows/OpenGrind.App/Assets/Package/*.png) from the Mac's app icon drawing, shared/ having no
second copy of it: mac/scripts/app/icon/icon.svg (and icon-small.svg for 48 px and under). The committed PNGs are the output;
a package build needs no Chrome. Run it on a Mac with Google Chrome (the drawing uses SVG filters) when the icon changes.

The drawing's squircle spans 100..924 of its 1024 box, with the macOS margin and shadow around it. A Windows tile has no such
margin, so the squircle is cropped to fill the tile's height (Square logos) or 78% of it (the wide tile and the splash screen).
Every asset is written at the five scales Windows asks for (100, 125, 150, 200, 400); the 44 x 44 app icon also at the target
sizes the taskbar, Start's list and the title bar ask for, plain and as `altform-unplated` (no backplate, which is how the
icon is meant to look in the taskbar). The window's own icon, Assets/OpenGrind.ico (the taskbar and title bar of a build that isn't
installed as a package), is packed from those target sizes, so it fills its square too.

  windows/tools/make-logos.py
"""
import pathlib
import struct
import subprocess
import sys
import tempfile

ROOT = pathlib.Path(__file__).resolve().parents[2]
ICONS = ROOT / "mac/scripts/app/icon"
OUT = ROOT / "windows/OpenGrind.App/Assets/Package"
CHROME = "/Applications/Google Chrome.app/Contents/MacOS/Google Chrome"
SCALES = (100, 125, 150, 200, 400)
# (file stem, width, height, fraction of the height the squircle takes)
ASSETS = (
    ("Square44x44Logo", 44, 44, 1.0),
    ("Square150x150Logo", 150, 150, 1.0),
    ("StoreLogo", 50, 50, 1.0),
    ("Wide310x150Logo", 310, 150, 0.78),
    ("SplashScreen", 620, 300, 0.62),
)
TARGETS = (16, 24, 32, 48, 256)
ICO = ROOT / "windows/OpenGrind.App/Assets/OpenGrind.ico"
LO, HI = 100, 924  # the squircle's edges in the drawing


def render(svg: pathlib.Path, width: int, height: int, fraction: float, out: pathlib.Path) -> None:
    side = height * fraction                  # the squircle's size on the canvas
    full = side * 1024 / (HI - LO)            # the whole 1024 box at that size
    left = (width - side) / 2 - LO * full / 1024
    top = (height - side) / 2 - LO * full / 1024
    page = (f'<body style="margin:0;background:transparent;width:{width}px;height:{height}px;overflow:hidden;position:relative">'
            f'<img src="{svg.as_uri()}" style="position:absolute;left:{left}px;top:{top}px;width:{full}px;height:{full}px"></body>')
    with tempfile.TemporaryDirectory() as work:
        html = pathlib.Path(work) / "p.html"
        html.write_text(page)
        subprocess.run([CHROME, "--headless=new", "--disable-gpu", "--hide-scrollbars", "--force-device-scale-factor=1",
                        f"--window-size={width},{height}", "--default-background-color=00000000",
                        f"--screenshot={out}", html.as_uri()], check=True, stderr=subprocess.DEVNULL)


def write_ico() -> None:
    """Packs the target-size logos into the window's .ico, one PNG per size."""
    pngs = [(OUT / f"Square44x44Logo.targetsize-{size}.png").read_bytes() for size in TARGETS]
    head = struct.pack("<HHH", 0, 1, len(pngs))
    offset = len(head) + 16 * len(pngs)
    entries = b""
    for size, png in zip(TARGETS, pngs):
        side = 0 if size >= 256 else size
        entries += struct.pack("<BBBBHHII", side, side, 0, 0, 1, 32, len(png), offset)
        offset += len(png)
    ICO.write_bytes(head + entries + b"".join(pngs))


def main() -> None:
    if not pathlib.Path(CHROME).exists():
        sys.exit(f"make-logos.py needs Google Chrome at {CHROME}")
    OUT.mkdir(parents=True, exist_ok=True)
    for old in OUT.glob("*.png"):
        old.unlink()
    for stem, w, h, fraction in ASSETS:
        for scale in SCALES:
            render(ICONS / "icon.svg", w * scale // 100, h * scale // 100, fraction, OUT / f"{stem}.scale-{scale}.png")
    for size in TARGETS:
        svg = ICONS / ("icon-small.svg" if size <= 48 else "icon.svg")
        render(svg, size, size, 1.0, OUT / f"Square44x44Logo.targetsize-{size}.png")
        render(svg, size, size, 1.0, OUT / f"Square44x44Logo.targetsize-{size}_altform-unplated.png")
    write_ico()
    print(f"{len(list(OUT.glob('*.png')))} logos in {OUT.relative_to(ROOT)}")


if __name__ == "__main__":
    main()
