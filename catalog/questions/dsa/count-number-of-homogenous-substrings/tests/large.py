"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000
LETTERS = "abcdefghijklmnopqrstuvwxyz"


def all_same(rng):
    # One letter all the way: the largest answer the limits allow.
    return {"s": "z" * N}


def random_letters(rng):
    # Little repetition: most runs are a single letter long.
    return {"s": "".join(LETTERS[rng.int(0, 25)] for _ in range(N))}


def long_runs(rng):
    # Long stretches of one letter, each one up to 3,000 letters long.
    parts = []
    total = 0
    while total < N:
        length = rng.int(1, 3000)
        parts.append(LETTERS[rng.int(0, 25)] * length)
        total += length
    return {"s": "".join(parts)[:N]}
