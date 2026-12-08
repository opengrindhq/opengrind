"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_targets(rng):
    # Values and the step size both spread across the whole range.
    return {"nums": [rng.int(1, 10**9) for _ in range(N)], "space": rng.int(1, 10**9)}


def one_chain(rng):
    # Every target is a multiple of 7, so one seed can reach them all in a single chain.
    return {"nums": [7 * rng.int(1, 142_857_142) for _ in range(N)], "space": 7}


def crowded_values(rng):
    # Values from a small range, so many targets share a value.
    return {"nums": [rng.int(1, 5_000) for _ in range(N)], "space": rng.int(1, 5_000)}
