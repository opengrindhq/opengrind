"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100


def random_values(rng):
    return {"arr": [rng.int(1, 1000) for _ in range(N)], "k": 1000}


def ones(rng):
    # Every subset of the same size has the same sum, so the count is a binomial coefficient.
    return {"arr": [1] * N, "k": 50}


def top_values(rng):
    return {"arr": [1000] * N, "k": 1000}
