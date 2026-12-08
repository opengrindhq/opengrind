"""Checks the Store listing against Partner Center's limits (windows/tools/store/listing.json).

    python3 windows/tools/store/check_listing.py [--allow-todo]

Fails on a field over its limit, a screenshot that isn't a PNG of at least 1366 x 768, a link to another site in the text (AGENTS.md),
and on any value that is still a TODO unless --allow-todo is given. Run it before uploading anything.
"""
import json, re, struct, sys
from pathlib import Path

here = Path(__file__).parent
listing = json.loads((here / "listing.json").read_text())
limits = listing["limits"]
problems = []


def over(label, text, maximum):
    if len(text) > maximum:
        problems.append(f"{label}: {len(text)} characters, the limit is {maximum}")


description = (here / listing["descriptionFile"]).read_text().strip()
notes = (here / listing["releaseNotesFile"]).read_text().strip()
over("name", listing["name"], limits["name"])
over("shortDescription", listing["shortDescription"], limits["shortDescription"])
over("description", description, limits["description"])
over("release notes", notes, limits["releaseNotes"])
over("copyright", listing["copyright"], limits["copyright"])
if len(listing["features"]) > limits["features"]["count"]:
    problems.append("too many features")
for feature in listing["features"]:
    over(f"feature {feature[:30]!r}", feature, limits["features"]["each"])
if len(listing["searchTerms"]) > limits["searchTerms"]["count"]:
    problems.append("too many search terms")
for term in listing["searchTerms"]:
    over(f"search term {term!r}", term, limits["searchTerms"]["each"])

shots = listing["screenshots"]
if not 1 <= len(shots) <= limits["screenshots"]["count"]:
    problems.append(f"{len(shots)} screenshots, Partner Center takes 1 to {limits['screenshots']['count']}")
for shot in shots:
    over(f"caption of {shot['file']}", shot["caption"], limits["screenshots"]["caption"])
    data = (here / shot["file"]).read_bytes()[:24]
    if data[:8] != b"\x89PNG\r\n\x1a\n":
        problems.append(f"{shot['file']} is not a PNG")
        continue
    width, height = struct.unpack(">II", data[16:24])
    if width < limits["screenshots"]["minWidth"] or height < limits["screenshots"]["minHeight"]:
        problems.append(f"{shot['file']} is {width} x {height}, the Store wants at least 1366 x 768")

texts = [description, notes, listing["shortDescription"], listing["copyright"], *listing["features"], *listing["searchTerms"], *(s["caption"] for s in shots)]
for text in texts:
    if re.search(r"https?://|www\.|\.com\b|\.org\b", text, re.I):
        problems.append(f"a link or site name in the listing text: {text[:50]!r}")

todo = [name for name, value in {"support.email": listing["support"]["email"], "developedBy": listing["developedBy"]}.items() if str(value).startswith("TODO")]
if todo and "--allow-todo" not in sys.argv:
    problems.append("still to fill in: " + ", ".join(todo))

if problems:
    print("Store listing problems:\n  " + "\n  ".join(problems))
    sys.exit(1)
print(f"store listing ok ({len(shots)} screenshots, description {len(description)} characters)")
