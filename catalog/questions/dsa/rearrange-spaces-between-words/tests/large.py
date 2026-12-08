"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def lone_word(rng):
    # One word at the longest allowed length, with the full 99 spaces after it.
    return {"text": "k" + " " * 99}


def alternating(rng):
    # Fifty one-letter words: 49 gaps share 50 spaces, so the spare space goes at the end.
    return {"text": "a " * 50}


def scattered(rng):
    # Random words and small gaps, built out to the longest allowed length.
    out = ""
    while len(out) < 100:
        out += " " * rng.int(0, 3)
        out += "".join(chr(97 + rng.int(0, 25)) for _ in range(rng.int(1, 6)))
    return {"text": out[:100]}


def random_gaps(rng):
    # A short run of words with wide, uneven gaps and some spaces at the front.
    out = " " * rng.int(0, 9)
    for _ in range(rng.int(2, 8)):
        out += chr(97 + rng.int(0, 25)) * rng.int(1, 4)
        out += " " * rng.int(1, 9)
    return {"text": out[:100]}
