"""Cut Cascadia Mono for the statement pages: static weights, Latin, maths and the like, and superscript digits drawn from the
full digits at a size that reads at 11.5 px (Cascadia's own are about a third of a digit's height and blur to a dot).

    pip install fonttools brotli pillow
    python page_mono.py ../../OpenGrind.App/Assets/Fonts/CascadiaMono.ttf '../../OpenGrind.App/Assets/Fonts/CascadiaMono-Page-{w}.woff2' [preview.png]
"""
import sys
from fontTools.ttLib import TTFont
from fontTools.varLib import instancer
from fontTools.subset import Subsetter, Options
from fontTools.ttLib.tables._g_l_y_f import GlyphComponent, Glyph
from fontTools.pens.boundsPen import BoundsPen

SRC, OUT = sys.argv[1], sys.argv[2]
SUPS = {0x2070: "0", 0x00B9: "1", 0x00B2: "2", 0x00B3: "3", 0x2074: "4", 0x2075: "5", 0x2076: "6", 0x2077: "7", 0x2078: "8", 0x2079: "9"}
UNICODES = list(range(0x20, 0x7F)) + list(range(0xA0, 0x180)) + list(range(0x370, 0x400)) + list(range(0x2000, 0x2070)) \
    + list(range(0x2070, 0x20A0)) + [0x20AC] + list(range(0x2190, 0x2400)) + list(range(0x2500, 0x2580)) + list(range(0x25A0, 0x2600))
SCALE = float(sys.argv[4]) if len(sys.argv) > 4 else 0.62

# 400 and 600 for light pages; 340 and 540 for dark ones, where light text on a dark panel draws heavier than the Mac's does.
for weight in (340, 400, 540, 600):
    font = TTFont(SRC)
    font = instancer.instantiateVariableFont(font, {"wght": weight})
    cmap = font.getBestCmap()
    glyf = font["glyf"]
    hmtx = font["hmtx"]
    gs = font.getGlyphSet()
    digit_top = 0
    b = BoundsPen(gs); gs[cmap[ord("4")]].draw(b); digit_top = b.bounds[3]
    cap = font["OS/2"].sCapHeight
    for code, digit in SUPS.items():
        name = cmap.get(code)
        if name is None:
            continue
        base = cmap[ord(digit)]
        width = hmtx[base][0]
        comp = GlyphComponent()
        comp.glyphName = base
        # Centred in the cell, its top at the cap height, as SF Mono sets them.
        comp.x = round(width * (1 - SCALE) / 2)
        comp.y = round(cap - digit_top * SCALE)
        comp.transform = [[SCALE, 0], [0, SCALE]]
        comp.flags = 0x4  # ROUND_XY_TO_GRID
        g = Glyph()
        g.numberOfContours = -1
        g.components = [comp]
        glyf[name] = g
        hmtx[name] = (width, comp.x)
    opts = Options()
    opts.layout_features = ["*"]
    opts.flavor = "woff2"
    opts.notdef_outline = True
    sub = Subsetter(opts)
    sub.populate(unicodes=UNICODES)
    sub.subset(font)
    font.flavor = "woff2"
    font.save(OUT.replace("{w}", str(weight)))
    print(weight, "ok")

if len(sys.argv) > 3:
    from PIL import Image, ImageDraw, ImageFont
    im = Image.new("RGB", (600, 120), "white")
    d = ImageDraw.Draw(im)
    for i, w in enumerate((400, 600)):
        tt = TTFont(OUT.replace("{w}", str(w)))
        tt.flavor = None
        tmp = sys.argv[3] + f".{w}.ttf"
        tt.save(tmp)
        f = ImageFont.truetype(tmp, 23)
        d.text((10, 10 + i * 50), "2 ≤ n ≤ 10⁴  −10⁹ x² 10¹⁰", font=f, fill="black")
    im.save(sys.argv[3])
