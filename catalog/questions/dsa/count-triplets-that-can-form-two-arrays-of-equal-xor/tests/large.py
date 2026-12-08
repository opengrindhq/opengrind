"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 300


def small_random(rng):
    return {"arr": [rng.int(1, 10) for _ in range(20)]}


def random_row(rng):
    return {"arr": [rng.int(1, 100_000_000) for _ in range(N)]}


def all_ones(rng):
    return {"arr": [1] * N}


def small_values(rng):
    return {"arr": [rng.int(1, 3) for _ in range(N)]}


def limits(rng):
    # Both ends of the value range, at the length limit.
    return {"arr": [100_000_000 if i % 2 == 0 else 1 for i in range(N)]}
