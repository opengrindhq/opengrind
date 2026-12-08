"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def big_random(rng):
    # Anywhere in the upper part of the range, so the answer is often long or missing.
    return {"k": rng.int(60_000, 100_000)}


def big_odd(rng):
    # Odd values are never even, so the answer is decided by the other factors.
    return {"k": 2 * rng.int(30_000, 49_999) + 1}


def big_multiple_of_five(rng):
    # Multiples of five never have a repunit multiple, since every repunit ends in 1.
    return {"k": 5 * rng.int(10_000, 20_000)}
