"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000
LETTERS = "abcdefghijklmnopqrstuvwxyz"


def random_text(rng):
    return {"s": "".join(LETTERS[rng.int(0, 25)] for _ in range(N))}


def alphabet_cycle(rng):
    return {"s": (LETTERS * (N // 26 + 1))[:N]}


def all_z(rng):
    return {"s": "z" * N}
