#!/usr/bin/env python3
"""Renders utterances.json with several voices into audio/<voice>/<id>.wav (16 kHz mono, 16-bit).

    python3 tools/stt-bench/render.py                 # every voice below, skipping files that exist
    python3 tools/stt-bench/render.py rishi aman      # just these
    python3 tools/stt-bench/render.py --force rishi   # re-render

macOS voices go through `say`. PocketTTS voices (`pocket-<name>`) go through the release CLI
(`swift build -c release --product opengrind` first), which renders them in-process at temperature 0
so a re-render gives the same audio. The audio is not committed: it is ~90 MB and regenerates
in about eight minutes.
"""

import json
import os
import subprocess
import sys

HERE = os.path.dirname(os.path.abspath(__file__))
ROOT = os.path.dirname(os.path.dirname(HERE))

# name -> (say voice, words per minute or None for the voice's own rate)
SAY_VOICES = {
    "rishi": ("Rishi", None),          # en_IN
    "aman": ("Aman", None),            # en_IN
    "tara": ("Tara", None),            # en_IN
    "rishi-fast": ("Rishi", 220),      # en_IN, a candidate talking quickly
    "samantha": ("Samantha", None),    # en_US
    "daniel": ("Daniel", None),        # en_GB
}
POCKET_VOICES = ["pocket-alba"]
DEFAULT_VOICES = list(SAY_VOICES) + POCKET_VOICES


def main(argv):
    force = "--force" in argv
    names = [a for a in argv if not a.startswith("--")] or DEFAULT_VOICES
    corpus = json.load(open(os.path.join(HERE, "utterances.json")))["utterances"]
    for name in names:
        out_dir = os.path.join(HERE, "audio", name)
        os.makedirs(out_dir, exist_ok=True)
        if name in SAY_VOICES:
            voice, rate = SAY_VOICES[name]
            done = 0
            for u in corpus:
                path = os.path.join(out_dir, u["id"] + ".wav")
                if os.path.exists(path) and not force:
                    continue
                command = ["say", "-v", voice, "--file-format=WAVE", "--data-format=LEI16@16000", "-o", path]
                if rate:
                    command += ["-r", str(rate)]
                subprocess.run(command + ["--", u.get("tts", u["text"])], check=True)
                done += 1
            print(f"{name}: rendered {done}, {len(corpus) - done} already there")
        elif name.startswith("pocket-"):
            cli = os.path.join(ROOT, ".build", "release", "opengrind")
            command = [cli, "bench", "accuracy", "--corpus", HERE, "--render", name]
            if force:
                command.append("--force")
            subprocess.run(command, check=True)
        else:
            sys.exit(f"unknown voice {name}; known: {', '.join(DEFAULT_VOICES)}")


if __name__ == "__main__":
    main(sys.argv[1:])
