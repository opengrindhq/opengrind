"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100
LETTERS = "abcdefghijklmnopqrstuvwxyz"


def _word_from(rng, ring):
    # Every letter of the word is taken from the dial, so the word can always be spelled.
    return "".join(ring[rng.int(0, len(ring) - 1)] for _ in range(N))


def five_letters(rng):
    ring = "".join("abcde"[rng.int(0, 4)] for _ in range(N))
    return {"ring": ring, "key": _word_from(rng, ring)}


def wide_dial(rng):
    ring = "".join(LETTERS[rng.int(0, 25)] for _ in range(N))
    return {"ring": ring, "key": _word_from(rng, ring)}


def spin(rng):
    return {"ring": (LETTERS * 4)[:N], "key": ("zyxwvu" * 17)[:N]}
