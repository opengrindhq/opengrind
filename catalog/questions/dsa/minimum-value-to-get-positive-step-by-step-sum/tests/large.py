"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100


def random_list(rng):
    # Random values across the full range, at the largest length.
    return {"nums": [rng.int(-100, 100) for _ in range(N)]}


def all_minus_hundred(rng):
    # Every step drops by the most allowed, so the start must climb as high as it can.
    return {"nums": [-100] * N}


def all_hundred(rng):
    # Every step adds the most allowed, so the running total never dips.
    return {"nums": [100] * N}
