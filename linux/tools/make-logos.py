#!/usr/bin/env python3
"""Generates Linux hicolor PNG icons (linux/OpenGrind.App/Assets/Icons/opengrind-<size>.png)
from the Mac app icon SVGs (mac/scripts/app/icon/icon.svg and icon-small.svg).

Run once whenever the icon changes; the generated PNGs are committed so builds need no Chrome.
"""
import pathlib
import shutil
import subprocess
import sys
import tempfile

ROOT = pathlib.Path(__file__).resolve().parents[2]
ICONS = ROOT / "mac/scripts/app/icon"
OUT = ROOT / "linux/OpenGrind.App/Assets/Icons"
SIZES = (16, 24, 32, 48, 64, 128, 256, 512)
LO, HI = 100, 924


def find_chrome() -> str:
    for candidate in ("google-chrome", "chromium", "chromium-browser", "/usr/bin/google-chrome"):
        path = shutil.which(candidate) if "/" not in candidate else (candidate if pathlib.Path(candidate).exists() else None)
        if path:
            return path
    sys.exit("make-logos.py requires google-chrome or chromium on PATH")


def render(chrome: str, svg: pathlib.Path, size: int, out: pathlib.Path) -> None:
    side = float(size)
    full = side * 1024.0 / (HI - LO)
    left = (size - side) / 2.0 - LO * full / 1024.0
    top = (size - side) / 2.0 - LO * full / 1024.0
    page = (
        f'<body style="margin:0;background:transparent;width:{size}px;height:{size}px;overflow:hidden;position:relative">'
        f'<img src="{svg.as_uri()}" style="position:absolute;left:{left}px;top:{top}px;width:{full}px;height:{full}px"></body>'
    )
    with tempfile.TemporaryDirectory() as work:
        html = pathlib.Path(work) / "p.html"
        html.write_text(page)
        subprocess.run(
            [
                chrome,
                "--headless=new",
                "--no-sandbox",
                "--disable-gpu",
                "--hide-scrollbars",
                "--force-device-scale-factor=1",
                f"--window-size={size},{size}",
                "--default-background-color=00000000",
                f"--screenshot={out}",
                html.as_uri(),
            ],
            check=True,
            stderr=subprocess.DEVNULL,
        )


def main() -> None:
    chrome = find_chrome()
    OUT.mkdir(parents=True, exist_ok=True)
    for size in SIZES:
        svg = ICONS / ("icon-small.svg" if size <= 48 else "icon.svg")
        render(chrome, svg, size, OUT / f"opengrind-{size}.png")
    print(f"{len(SIZES)} icons written to {OUT.relative_to(ROOT)}")


if __name__ == "__main__":
    main()
