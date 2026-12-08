"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 2000


def all_same(rng):
    return {"s": "a" * N}


def two_letters(rng):
    return {"s": "".join("ab"[rng.int(0, 1)] for _ in range(N))}


def alphabet(rng):
    return {"s": "".join(chr(97 + rng.int(0, 25)) for _ in range(N))}
