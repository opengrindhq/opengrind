"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_seeds(rng):
    return {
        "plant_time": [rng.int(1, 10_000) for _ in range(N)],
        "grow_time": [rng.int(1, 10_000) for _ in range(N)],
    }


def max_seeds(rng):
    # Every seed at the limit: the planting work alone is 10^9 days.
    return {"plant_time": [10_000] * N, "grow_time": [10_000] * N}


def equal_growth(rng):
    return {
        "plant_time": [rng.int(1, 10_000) for _ in range(N)],
        "grow_time": [5_000] * N,
    }
