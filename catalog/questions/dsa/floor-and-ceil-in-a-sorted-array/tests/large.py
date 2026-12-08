"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_sorted(rng):
    return {"nums": sorted(rng.int(1, 99_999) for _ in range(N)), "x": rng.int(1, 99_999)}


def same_value(rng):
    # Every value equal, and x just below it: no floor, the ceiling is the shared value.
    return {"nums": [50_000] * N, "x": 49_999}


def spread_evenly(rng):
    # Values climb from 1 to 99,999 with no big gaps, so the boundary sits somewhere in the middle.
    return {"nums": [1 + (i * 99_998) // (N - 1) for i in range(N)], "x": 77_777}
