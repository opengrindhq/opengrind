"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 400_000
LETTERS = "abcdefghijklmnopqrstuvwxyz"


def random_string(rng):
    return {"s": "".join(LETTERS[rng.int(0, 25)] for _ in range(N))}


def all_z(rng):
    # One letter throughout: every prefix ties, and the whole string is the answer.
    return {"s": "z" * N}


def alphabet_row(rng):
    # The alphabet over and over: the largest letter comes back every 26 positions.
    return {"s": (LETTERS * (N // 26 + 1))[:N]}
