"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

LOW = 2 ** 30
HIGH = 2 ** 31 - 1


def random_huge(rng):
    # Any number in the top half of the allowed range.
    return {"n": rng.int(LOW, HIGH)}


def odd_huge(rng):
    # Odd numbers near the limit: each one starts with a choice of neighbour.
    return {"n": rng.int(LOW, HIGH) | 1}


def even_huge(rng):
    # Even numbers near the limit: the first move is always a halving.
    return {"n": rng.int(LOW, HIGH - 1) & ~1}
