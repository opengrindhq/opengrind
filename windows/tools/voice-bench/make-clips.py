#!/usr/bin/env python3
"""Renders a few lines of the Mac's speech bench (mac/tools/stt-bench/utterances.json) with the Mac's
synthetic voices into <out>/clips.json and <out>/<voice>-<id>.wav (16 kHz mono, 16-bit), for the voice bench.

    python3 -I windows/tools/voice-bench/make-clips.py ~/VMs/opengrind-win11/voice-clips

No recording of a person is used or made: `say` is the macOS system voice. It also writes `reference.wav`,
a few seconds of one voice for the bench's text-to-speech to take as the voice to speak in. The folder goes to
the VM with `win.sh`'s scp, not into the repo.
"""

import json
import os
import subprocess
import sys

HERE = os.path.dirname(os.path.abspath(__file__))
CORPUS = os.path.join(HERE, "..", "..", "..", "mac", "tools", "stt-bench", "utterances.json")
VOICES = {"samantha": "Samantha", "rishi": "Rishi"}   # en_US, en_IN
PER_KIND = {"complexity": 3, "technique": 3, "identifier": 3, "conversation": 3}
REFERENCE = "Picture a row of houses along a quiet street, each with a small garden and a different coloured door."


def say(voice, text, path):
    subprocess.run(["say", "-v", voice, "--file-format=WAVE", "--data-format=LEI16@16000", "-o", path, text], check=True)


def main(argv):
    if len(argv) != 1:
        sys.exit(__doc__)
    out = os.path.abspath(os.path.expanduser(argv[0]))
    os.makedirs(out, exist_ok=True)
    corpus = json.load(open(CORPUS))["utterances"]
    taken = {k: 0 for k in PER_KIND}
    chosen = []
    for u in corpus:
        k = u["kind"]
        if k in taken and taken[k] < PER_KIND[k]:
            taken[k] += 1
            chosen.append(u)
    clips = []
    for key, voice in VOICES.items():
        for u in chosen:
            name = f"{key}-{u['id']}.wav"
            say(voice, u.get("tts", u["text"]), os.path.join(out, name))
            clips.append({"file": name, "voice": key, "id": u["id"], "kind": u["kind"], "text": u["text"]})
    say("Samantha", REFERENCE, os.path.join(out, "reference.wav"))
    json.dump({"clips": clips}, open(os.path.join(out, "clips.json"), "w"), indent=1)
    print(f"{len(clips)} clips in {out}")


main(sys.argv[1:])
