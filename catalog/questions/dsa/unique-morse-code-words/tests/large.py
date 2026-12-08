"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

LETTERS = "abcdefghijklmnopqrstuvwxyz"


def random_words(rng):
    return {"words": ["".join(LETTERS[rng.int(0, 25)] for _ in range(rng.int(1, 12))) for _ in range(100)]}


def full_length_words(rng):
    return {"words": ["".join(LETTERS[rng.int(0, 25)] for _ in range(12)) for _ in range(100)]}


def same_word(rng):
    return {"words": ["zebra"] * 100}
