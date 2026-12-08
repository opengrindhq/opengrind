"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_reach(rng):
    # Random values with a reach of about half the row, so looking back over every earlier entry is far too slow.
    return {"nums": [rng.int(-10_000, 10_000) for _ in range(N)], "k": rng.int(40_000, 60_000)}


def top_values(rng):
    # Every number at the top of the range, with the reach covering the whole row.
    return {"nums": [10_000] * N, "k": N}


def bottom_values(rng):
    # Every number at the bottom of the range: the walk should take as few steps as it can.
    return {"nums": [-10_000] * N, "k": N}


def narrow_reach(rng):
    # Random values with a reach of two: the window is tiny, but the row is long.
    return {"nums": [rng.int(-10_000, 10_000) for _ in range(N)], "k": 2}
