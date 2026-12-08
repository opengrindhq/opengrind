"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_values(rng):
    return {"nums": [rng.int(1, 1_000_000_000) for _ in range(N)]}


def small_values(rng):
    return {"nums": [rng.int(1, 7) for _ in range(N)]}


def limit_values(rng):
    return {"nums": [rng.int(999_999_000, 1_000_000_000) for _ in range(N)]}
