"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def spread_random(rng):
    return {"power": [rng.int(1, 1_000_000_000) for _ in range(N)]}


def multiples_of_three(rng):
    return {"power": [3 * rng.int(1, 333_333_333) for _ in range(N)]}


def clustered(rng):
    return {"power": [rng.int(1, 5_000) for _ in range(N)]}
