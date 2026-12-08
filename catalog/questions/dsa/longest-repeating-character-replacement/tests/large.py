"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000
LETTERS = "ABCDEFGHIJKLMNOPQRSTUVWXYZ"


def half_and_half(rng):
    return {"s": "A" * 50_000 + "B" * 50_000, "k": 50_000}


def one_letter_long(rng):
    return {"s": "Q" * N, "k": 0}


def random_long(rng):
    return {"s": "".join(LETTERS[rng.int(0, 25)] for _ in range(N)), "k": 50_000}
