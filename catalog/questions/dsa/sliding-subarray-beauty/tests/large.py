"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_row(rng):
    return {"nums": [rng.int(-50, 50) for _ in range(N)], "k": 5000, "x": 2500}


def deep_negatives(rng):
    # Mostly negative values, and x close to k, so the answer sits deep in every run.
    return {"nums": [rng.int(-50, 3) for _ in range(N)], "k": 60000, "x": 50000}


def extremes(rng):
    # Only the two limits, so the same few values repeat all the way through.
    return {"nums": [50 if rng.int(0, 1) else -50 for _ in range(N)], "k": 1000, "x": 500}
