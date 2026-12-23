"""Draw the app's own few symbols (Platform/Symbols.cs), which Segoe Fluent Icons has nothing like, on Fluent's grid.

    pip install fonttools skia-pathops pillow
    python own_symbols.py <SegoeIcons.ttf from a Windows 11> ../../OpenGrind.App/Assets/Fonts/OpenGrindSymbols.ttf [preview.png]

Segoe's font is read only to check the code points are free (`-` skips that); nothing of it is copied.
"""
import sys
import pathops
from fontTools.fontBuilder import FontBuilder
from fontTools.pens.ttGlyphPen import TTGlyphPen
from fontTools.ttLib import TTFont

W = 128


def stroked(build):
    p = pathops.Path()
    build(p)
    p.stroke(W, pathops.LineCap.ROUND_CAP, pathops.LineJoin.ROUND_JOIN, 4)
    p.convertConicsToQuads()
    return p


def pulse(p):
    pts = [(192, 1024), (600, 1024), (790, 1600), (1060, 420), (1250, 1200), (1370, 1024), (1856, 1024)]
    p.moveTo(*pts[0])
    for x, y in pts[1:]:
        p.lineTo(x, y)


def waveform(p):
    xs = [304, 544, 784, 1024, 1264, 1504, 1744]
    hs = [150, 400, 720, 330, 560, 260, 110]
    for x, h in zip(xs, hs):
        p.moveTo(x, 1024 - h)
        p.lineTo(x, 1024 + h)


def circle(p, cx, cy, r):
    k = 0.5523 * r
    p.moveTo(cx + r, cy)
    p.cubicTo(cx + r, cy + k, cx + k, cy + r, cx, cy + r)
    p.cubicTo(cx - k, cy + r, cx - r, cy + k, cx - r, cy)
    p.cubicTo(cx - r, cy - k, cx - k, cy - r, cx, cy - r)
    p.cubicTo(cx + k, cy - r, cx + r, cy - k, cx + r, cy)
    p.close()


def person_circle(p):
    circle(p, 1024, 1024, 832)
    circle(p, 1024, 1210, 290)
    p.moveTo(470, 430)
    p.cubicTo(620, 700, 820, 780, 1024, 780)
    p.cubicTo(1228, 780, 1428, 700, 1578, 430)


def flag(p):
    p.moveTo(430, 230)
    p.lineTo(430, 1800)


def cloth(p):
    p.moveTo(430, 1720)
    p.lineTo(1640, 1720)
    p.lineTo(1360, 1300)
    p.lineTo(1640, 880)
    p.lineTo(430, 880)
    p.close()


glyphs = {0xF8F0: ("pulse", pulse), 0xF8F1: ("waveform", waveform), 0xF8F2: ("personCircle", person_circle), 0xF8F3: ("flagFill", flag)}
# The inside of a symbol that is solid: the rest are lines.
filled = {"flagFill": cloth}
if sys.argv[1] != "-":
    seg = TTFont(sys.argv[1]).getBestCmap()
    assert not any(c in seg for c in glyphs)
outlines = {".notdef": TTGlyphPen(None).glyph()}
for code, (name, build) in glyphs.items():
    path = stroked(build)
    if name in filled:
        inside = pathops.Path()
        filled[name](inside)
        path = pathops.op(pathops.op(path, stroked(filled[name]), pathops.PathOp.UNION), inside, pathops.PathOp.UNION)
        path.convertConicsToQuads()
    path.simplify()
    pen = TTGlyphPen(None)
    path.draw(pen)
    outlines[name] = pen.glyph()
order = [".notdef"] + [n for n, _ in glyphs.values()]
fb = FontBuilder(2048, isTTF=True)
fb.setupGlyphOrder(order)
fb.setupCharacterMap({c: n for c, (n, _) in glyphs.items()})
fb.setupGlyf(outlines)
fb.setupHorizontalMetrics({n: (2048, 0) for n in order})
fb.setupHorizontalHeader(ascent=2048, descent=0)
fb.setupNameTable({"familyName": "OpenGrind Symbols", "styleName": "Regular"})
fb.setupOS2(sTypoAscender=2048, sTypoDescender=0, usWinAscent=2048, usWinDescent=0)
fb.setupPost()
fb.save(sys.argv[2])

if len(sys.argv) > 3:
    from PIL import Image, ImageDraw, ImageFont
    f = ImageFont.truetype(sys.argv[2], 40)
    g = ImageFont.truetype(sys.argv[1], 40)
    im = Image.new("RGB", (520, 70), "white")
    d = ImageDraw.Draw(im)
    for i, (fo, c) in enumerate([(f, 0xF8F0), (f, 0xF8F1), (f, 0xF8F2), (g, 0xE77B), (g, 0xE80F), (g, 0xE731), (g, 0xE9A4), (g, 0xE7A1)]):
        d.text((10 + i * 62, 10), chr(c), font=fo, fill="black")
    im.save(sys.argv[3])
