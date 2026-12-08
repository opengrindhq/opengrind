"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 1000


def random_parts(rng):
    # The largest k allowed, so the cut table does the most work.
    return {"nums": [rng.int(0, 10**6) for _ in range(N)], "k": 50}


def small_values(rng):
    return {"nums": [rng.int(0, 1000) for _ in range(N)], "k": rng.int(2, 50)}


def max_values(rng):
    # Every number at the limit, so the sums are as large as they can get.
    return {"nums": [10**6] * N, "k": 37}
