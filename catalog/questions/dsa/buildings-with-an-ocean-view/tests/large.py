"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_heights(rng):
    return {"heights": [rng.int(1, 1_000_000_000) for _ in range(N)]}


def falling_heights(rng):
    # Every building is taller than all the ones after it, so every building has a view and each check runs to the end.
    return {"heights": [1_000_000_000 - i for i in range(N)]}


def small_range(rng):
    return {"heights": [rng.int(1, 5) for _ in range(N)]}
