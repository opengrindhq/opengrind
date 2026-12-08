"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

WORDS = 1000


def random_words(rng):
    words = []
    for _ in range(WORDS):
        length = rng.int(1, 100)
        words.append("".join(chr(97 + rng.int(0, 25)) for _ in range(length)))
    return {"words": words}


def all_same(rng):
    # Every word is 100 a's: each needs 50 pairs, and exactly 50,000 pairs exist.
    return {"words": ["a" * 100 for _ in range(WORDS)]}
