"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""

N = 2000


def random_row(rng):
    return {"arr": [rng.int(1, 2000) for _ in range(N)]}


def rising_row(rng):
    # Sorted values: the cubes only go up or stay level, so the answer is large.
    return {"arr": sorted(rng.int(1, 2000) for _ in range(N))}


def full_row(rng):
    # Every cube the largest size allowed: each one needs its own tower.
    return {"arr": [2000] * N}
