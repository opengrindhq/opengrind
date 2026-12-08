"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

LETTERS = "abcdefghijklmnopqrstuvwxyz"
N = 100


def _word(rng, n):
    return "".join(LETTERS[rng.int(0, 25)] for _ in range(n))


def random_k(rng):
    return {"s": _word(rng, N), "k": rng.int(1, 100), "fill": LETTERS[rng.int(0, 25)]}


def k_ninety_nine(rng):
    return {"s": _word(rng, N), "k": 99, "fill": "q"}


def exact_fit(rng):
    return {"s": _word(rng, N), "k": 50, "fill": "j"}
