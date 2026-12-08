"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

LETTERS = "abcdefghijklmnopqrstuvwxyz"


def random_text(rng):
    # Long strings over the whole alphabet, with k anywhere up to half the length.
    n = rng.int(185, 200)
    s = "".join(LETTERS[rng.int(0, 25)] for _ in range(n))
    return {"s": s, "k": rng.int(1, n // 2)}


def tight_cuts(rng):
    # Full length with the largest k: every piece has exactly two letters.
    s = "".join("ab"[rng.int(0, 1)] for _ in range(200))
    return {"s": s, "k": 100}


def wide_alphabet(rng):
    # Long strings with a few cuts, so the pieces are long.
    n = rng.int(150, 200)
    s = "".join(LETTERS[rng.int(0, 25)] for _ in range(n))
    return {"s": s, "k": rng.int(2, 10)}
