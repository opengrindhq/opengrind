"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 1000
LETTERS = "abcdefghijklmnopqrstuvwxyz"


def random_words(rng):
    words = []
    for _ in range(N):
        length = rng.int(1, 50)
        words.append("".join(LETTERS[rng.int(0, 25)] for _ in range(length)))
    return {"words": words}


def binary_long_words(rng):
    # Only two letters, every word at the longest length: many joins merge letters, so the answer varies a lot.
    words = []
    for _ in range(N):
        words.append("".join("ab"[rng.int(0, 1)] for _ in range(50)))
    return {"words": words}


def single_letters_many(rng):
    return {"words": [LETTERS[rng.int(0, 2)] for _ in range(N)]}
