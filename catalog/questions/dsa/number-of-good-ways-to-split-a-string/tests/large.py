"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def two_letters(rng):
    return {"s": "".join("ab"[rng.int(0, 1)] for _ in range(100000))}


def three_blocks(rng):
    return {"s": "a" * 33333 + "b" * 33333 + "c" * 33334}


def all_same(rng):
    return {"s": "z" * 100000}
