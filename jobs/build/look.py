"""A story's pages as the apps draw them, and every picture on sheets, to look at before anyone reviews the question.

  python jobs/build/look.py <question id> <a folder that doesn't exist yet>      (or jobs/local/local.sh look <id> <folder>)

Builds the question, then writes:
  page-NN.html      each page of the story, each step ending with the map at its stage; open them in a browser
  all.html          the whole story on one page
  sheet-N.html      every picture, twelve to a sheet, each as it stands when its page opens
  *.png             the sheets and the pages, when Google Chrome or Chromium is on this machine
A picture that passes every check can still have words on a line or an arrow through a label: only looking finds that.
"""
import html
import json
import os
import pathlib
import re
import shutil
import subprocess
import sys

REPO = pathlib.Path(__file__).resolve().parents[2]
PER_SHEET = 12
CHROMES = ("/Applications/Google Chrome.app/Contents/MacOS/Google Chrome", "google-chrome", "chromium", "chromium-browser", "/opt/pw-browsers/chromium")


def swift_block(text, start):
    i = text.index(start)
    i = text.index('"""', i) + 3
    j = text.index('"""', i)
    body = text[i:j]
    lines = body.split('\n')[1:]
    # The closing delimiter's indentation is stripped from every line.
    indent = len(text[text.rindex('\n', 0, j) + 1:j])
    return '\n'.join(l[indent:] if l.startswith(' ' * indent) else l.lstrip() for l in lines)


def make_pages(built, out):
    """Every page of the built question as the Mac app puts it together (SystemDesignStoryPage.page); how many pictures it has."""
    repo = REPO
    chapter = (repo / 'mac/Sources/OpenGrindApp/SystemDesign/SystemDesignChapter.swift').read_text()
    css = swift_block(chapter, 'static let css: String =')
    css = css.replace('\\(Int(Metrics.readingWidth) + 2 * Int(Metrics.pageMargin))px', '720px').replace('\\(Int(Metrics.pageMargin))px', '28px')
    css = re.sub(r'\\\((BuildChapterPage|ApproachPage|CodeColours)\.css\)', '', css)
    assert '\\(' not in css, re.findall(r'\\\(.{0,40}', css)
    view = (repo / 'mac/Sources/OpenGrindApp/SystemDesign/SystemDesignPageView.swift').read_text()
    expand = swift_block(view, 'static let expandScript =')
    story_css = (repo / 'shared/web/story/story.css').read_text()
    story_js = (repo / 'shared/web/story/story.js').read_text()
    d = json.loads(built.read_text())
    story = d['story']
    secs = story['sections']
    steps = [s for s in secs if s['kind'] == 'step']
    stages = (story.get('map') or {}).get('stages') or []
    pages = [s for s in secs if s['kind'] not in ('question', 'go-deeper', 'goDeeper')]

    def esc(t, attr=False):
        return html.escape(t, quote=attr)

    def short(s):
        if s['kind'] == 'step':
            return re.sub(r'^Step\s+\d+\s*:\s*', '', s['title'])
        return s['title']

    def eyebrow(s):
        k = s['kind']
        return {'question': 'The question', 'step': f"Step {s.get('number') or 0} of {len(steps)}", 'scope': 'Before the design',
                'numbers': 'Before the design', 'final': 'The design, whole', 'interview': 'After the design', 'recap': 'After the design'}.get(k, 'Go deeper · optional')

    def stage(s):
        k = s['kind']
        if k in ('question', 'scope', 'numbers', 'go-deeper'):
            return -1, False
        if k == 'step':
            i = stages.index(s['map']) if s.get('map') in stages else -1
            return i, i >= 0 and s.get('map') == s['id']
        if k == 'final':
            return (stages.index(s['map']) if s.get('map') in stages else len(stages) - 1), False
        return len(stages) - 1, False

    number = {s['id']: s.get('number') or 0 for s in steps}

    def section(s):
        i, owns = stage(s)
        h = s['html']
        if s['kind'] == 'recap':
            h = re.sub(r'<li data-step="([^"]+)">(.*?)</li>', lambda m: f'<li data-step="{m.group(1)}">{m.group(2)}' + (f' <span class="to">Step {number[m.group(1)]}</span>' if m.group(1) in number else '') + '</li>', h, flags=re.S)
        ex = ''
        if s['kind'] == 'step' and s.get('exit'):
            ex = f'<aside class="exit"><p class="k">Before you go on</p><p>{esc(s["exit"])}</p></aside>'
        return (f'<section class="page" data-kind="{s["kind"]}" data-id="{esc(s["id"], True)}" data-number="{s.get("number") or ""}" data-stage="{i}" data-owns="{1 if owns else 0}">'
                f'<p class="eyebrow">{esc(eyebrow(s))}</p><h2>{esc(short(s))}</h2>' + h + so_far(s, i, owns) + way(s) + ex + '</section>')

    # As SystemDesignStoryPage: a step ends with the design at its stage; "What we're building" ends with the steps.
    def so_far(s, i, owns):
        if s['kind'] != 'step' or i < 0 or not (story.get('map') or {}).get('html'):
            return ''
        first = bool(steps) and steps[0]['id'] == s['id']
        title = 'The design so far' if first else f"The design after step {s.get('number') or 0}"
        sub = ('<i></i>The parts in purple are new in this step.' if owns and i > 0
               else 'The first version that works.' if first else 'This step adds no new parts.')
        return (f'<section class="sofar" data-stage="{i}" data-owns="{1 if owns and i > 0 else 0}"><h4>{title}</h4><p class="sub">{sub}</p>'
                '<div class="sofar-fig"></div></section>')

    def way(s):
        if s['kind'] != 'scope' or not steps:
            return ''
        rows = ''.join(f'<li><span>{t.get("number") or 0}</span>{esc(short(t))}</li>' for t in steps)
        n = len(steps)
        return (f'<section class="sofar way"><h4>The way through</h4><p class="sub">{n} {"step" if n == 1 else "steps"}, each adding one thing to the design.</p>'
                f'<ol>{rows}</ol></section>')

    def amap():
        drawn = (story.get('map') or {}).get('html') or ''
        return f'<div class="story-map" hidden>{drawn}</div>' if drawn else ''

    def page(at, thinking=False, still=False):
        if at == 0:
            own = next((s for s in secs if s['kind'] == 'question'), None)
            body = ('<section class="page" data-kind="question" data-stage="-1"><p class="eyebrow">The question</p>'
                    f'<h2>{esc(d["title"])}</h2>' + (own['html'] if own else '') + '</section>')
        else:
            shown = [pages[at - 1]] if at is not None else [s for s in secs if s['kind'] == 'question'] + pages
            body = ''.join(section(s) for s in shown)
        classes = ['story', 'wide'] + (['thinking'] if thinking else []) + (['still'] if still else [])
        return ('<!doctype html>\n<html lang="en"><head><meta charset="utf-8"><meta name="color-scheme" content="light dark">'
                f'<style>{css}\n{story_css}</style></head><body class="{" ".join(classes)}"><main id="doc"><div class="story-grid"><article>{body}</article>{amap()}</div></main>'
                f'<script>{expand}</script><script>{story_js}</script></body></html>')

    for at in range(len(pages) + 1):
        (out / f"page-{at:02d}.html").write_text(page(at))
    whole = page(None)
    (out / "all.html").write_text(whole)
    count = len(re.findall(r"<figure[^>]*data-figure=", "".join(s["html"] for s in secs)))
    sheets = max(1, -(-count // PER_SHEET))
    for n in range(sheets):
        (out / f"sheet-{n + 1}.html").write_text(whole.replace("</body>", SHEET % (n * PER_SHEET, (n + 1) * PER_SHEET) + "</body>"))
    return len(pages) + 1, sheets


# Run after the page's own script: the pictures of one sheet, side by side, each named by its id.
SHEET = """<style class="sheet">body{overflow:visible!important;margin:0}#sheet{display:grid;grid-template-columns:repeat(3,700px);gap:14px;padding:14px}
#sheet>div{zoom:.95}#sheet figure{margin:0!important;width:auto!important;max-width:none!important;transform:none!important}#sheet svg.sd{min-width:0!important;max-width:100%%!important;max-height:760px;height:auto}#sheet .expand{display:none}#sheet b{color:#c00;font:12px sans-serif}</style><script>
addEventListener('load',()=>{const all=[...document.querySelectorAll('article figure[data-figure]')].slice(%d,%d),sheet=document.createElement('div');
sheet.id='sheet';for(const f of all){const cell=document.createElement('div'),name=document.createElement('b');name.textContent=f.dataset.figure;
cell.append(name,f);sheet.append(cell)}document.head.append(document.querySelector("style.sheet"));document.body.replaceChildren(sheet)})</script>"""


def chrome():
    return next((c for c in CHROMES if os.path.exists(c) or shutil.which(c)), None)


def shoot(binary, page, size):
    subprocess.run([binary, "--headless=new", "--no-sandbox", "--hide-scrollbars", "--disable-gpu", "--blink-settings=preferredColorScheme=1", "--virtual-time-budget=3000", f"--window-size={size}",
                    f"--screenshot={page.with_suffix('.png')}", page.as_uri()], check=True, capture_output=True, timeout=90)


def main(args):
    if len(args) != 2 or pathlib.Path(args[1]).exists():
        sys.exit("usage: look.py <question id> <a folder that doesn't exist yet>")
    qid, out = args[0], pathlib.Path(args[1]).resolve()
    if out.is_relative_to(REPO):
        sys.exit("give a folder outside the repo")
    out.mkdir(parents=True)
    subprocess.run([sys.executable, str(REPO / "jobs/build/build.py"), str(out / "built"), f"--ids={qid}"], check=True, stdout=subprocess.DEVNULL)
    built = out / "built/q" / f"{qid}.json"
    if "story" not in json.loads(built.read_text()):
        sys.exit(f"{qid} is not written as a story")
    pages, sheets = make_pages(built, out)
    print(f"{pages} pages and {sheets} sheets of pictures in {out}")
    binary = chrome()
    if not binary:
        print("No Chrome found, so no PNGs: open the sheet-N.html files in a browser.")
        return
    for n in range(sheets):
        shoot(binary, out / f"sheet-{n + 1}.html", "2160,2600")
    for n in range(pages):
        shoot(binary, out / f"page-{n:02d}.html", "1240,1800")


if __name__ == "__main__":
    main(sys.argv[1:])
