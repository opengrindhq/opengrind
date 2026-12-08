"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""

N = 10_000


def random_wide(rng):
    return {"arr": [rng.int(-1_000_000_000, 1_000_000_000) for _ in range(N)], "k": 2_500}


def random_narrow(rng):
    return {"arr": [rng.int(0, 50) for _ in range(N)], "k": 5_000}


def random_distinct(rng):
    # Every value appears once, so each window's count equals its size.
    vals = list(range(-5_000, 5_000))
    rng.shuffle(vals)
    return {"arr": vals, "k": 7_000}
