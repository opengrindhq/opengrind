"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

WORDS = 90


def _letter(rng):
    return chr(ord("a") + rng.int(0, 25))


def long_circle(rng):
    # 90 four-letter words, each starting with the last letter of the one before, and the last word
    # ending with the first word's first letter: 449 characters, circular.
    first = _letter(rng)
    cur = first
    words = []
    for k in range(WORDS):
        mid = _letter(rng) + _letter(rng)
        last = first if k == WORDS - 1 else _letter(rng)
        words.append(cur + mid + last)
        cur = last
    return {"sentence": " ".join(words)}


def long_random(rng):
    # 90 random four-letter words: almost surely not circular.
    words = ["".join(_letter(rng) for _ in range(4)) for _ in range(WORDS)]
    return {"sentence": " ".join(words)}
