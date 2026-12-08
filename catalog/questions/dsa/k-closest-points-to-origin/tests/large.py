"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 10_000


def max_random(rng):
    return {"points": [[rng.int(-10_000, 10_000), rng.int(-10_000, 10_000)] for _ in range(N)], "k": 5_000}


def max_k_one(rng):
    # One answer out of many points, so the search must look at every point.
    return {"points": [[rng.int(-10_000, 10_000), rng.int(-10_000, 10_000)] for _ in range(N)], "k": 1}


def max_ties(rng):
    # Only 49 spots on the grid, so many points share a distance and the cut-off is a tie.
    return {"points": [[rng.int(-3, 3), rng.int(-3, 3)] for _ in range(N)], "k": 4_000}
