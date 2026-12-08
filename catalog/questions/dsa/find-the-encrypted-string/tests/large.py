"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

LETTERS = "abcdefghijklmnopqrstuvwxyz"


def random_letters(rng):
    # 100 random lowercase letters and a random step anywhere from 1 to 10,000.
    s = "".join(LETTERS[rng.int(0, 25)] for _ in range(100))
    return {"s": s, "k": rng.int(1, 10_000)}


def max_k_long(rng):
    # 100 letters in a fixed pattern, with the largest allowed step.
    s = "".join(LETTERS[(i * 7) % 26] for i in range(100))
    return {"s": s, "k": 10_000}


def same_letters(rng):
    # Every letter is the same, so any step leaves the string unchanged.
    return {"s": "z" * 100, "k": 7}


def random_small(rng):
    # A short random string, between 2 and 30 letters, with a random step.
    n = rng.int(2, 30)
    s = "".join(LETTERS[rng.int(0, 25)] for _ in range(n))
    return {"s": s, "k": rng.int(1, 10_000)}
