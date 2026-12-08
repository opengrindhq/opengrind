"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 1000


def all_max(rng):
    # Every entry at the top of its range: the running total reaches a thousand million.
    return {"nums": [1000000] * N}


def random_mixed(rng):
    return {"nums": [rng.int(-1000000, 1000000) for _ in range(N)]}


def small_values(rng):
    # Small steps that wander up and down, so the totals cross zero many times.
    return {"nums": [rng.int(-3, 3) for _ in range(N)]}
