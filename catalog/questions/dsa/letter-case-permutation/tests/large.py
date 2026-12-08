"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

LETTERS = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ"
ALL = LETTERS + "0123456789"
LENGTH = 12


def random_mix(rng):
    return {"s": "".join(ALL[rng.int(0, len(ALL) - 1)] for _ in range(LENGTH))}


def random_letters(rng):
    return {"s": "".join(LETTERS[rng.int(0, len(LETTERS) - 1)] for _ in range(LENGTH))}
