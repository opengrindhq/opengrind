"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100


def small_digits(rng):
    return {"nums": [rng.int(0, 9) for _ in range(N)]}


def big_values(rng):
    return {"nums": [rng.int(0, 1_000_000_000) for _ in range(N)]}
