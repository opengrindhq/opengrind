"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_big(rng):
    # Random values across the whole allowed range, so the sums wander up and down.
    return {"nums": [rng.int(-100_000, 100_000) for _ in range(N)]}


def all_max(rng):
    # Every number at the top of the range: the total is about 10 billion, too big for a 32-bit integer.
    return {"nums": [100_000] * N}


def falling_big(rng):
    # A steady slide from the top of the range to nearly the bottom.
    return {"nums": [100_000 - 2 * i for i in range(N)]}
