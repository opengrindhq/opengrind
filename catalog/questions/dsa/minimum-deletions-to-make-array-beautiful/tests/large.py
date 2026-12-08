"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100000


def random_values(rng):
    # Values from 0 to 100000 at full length; equal neighbours are rare, so few deletions are forced.
    return {"nums": [rng.int(0, 100000) for _ in range(N)]}


def all_zero(rng):
    # Every value equal: no pair can stay, so the answer is the whole list.
    return {"nums": [0] * N}


def small_values(rng):
    # Only the values 0, 1 and 2, so equal neighbours are everywhere.
    return {"nums": [rng.int(0, 2) for _ in range(N)]}
