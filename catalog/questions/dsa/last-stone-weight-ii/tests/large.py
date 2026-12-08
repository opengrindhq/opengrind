"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 30


def random_thirty(rng):
    return {"stones": [rng.int(1, 100) for _ in range(N)]}


def all_max(rng):
    # Thirty stones at the weight limit: an even count, so they can cancel out completely.
    return {"stones": [100] * N}


def small_random(rng):
    return {"stones": [rng.int(1, 10) for _ in range(N)]}
