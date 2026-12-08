"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 5000


def random_max(rng):
    # 5,000 values, each anywhere in the allowed range.
    return {"nums": [rng.int(1, 10_000) for _ in range(N)]}


def all_ones(rng):
    # The lowest value everywhere: every element after the first must be raised.
    return {"nums": [1] * N}


def all_max(rng):
    # The highest value everywhere.
    return {"nums": [10_000] * N}


def falling_max(rng):
    # Values fall from the top of the range by steps of 2, so every neighbour pair is out of order.
    return {"nums": [10_000 - 2 * i for i in range(N)]}
