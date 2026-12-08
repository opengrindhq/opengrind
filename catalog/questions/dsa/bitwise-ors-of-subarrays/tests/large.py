"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 50_000


def random_values(rng):
    return {"arr": [rng.int(0, 1_000_000_000) for _ in range(N)]}


def sparse_bits(rng):
    return {"arr": [1 << rng.int(0, 29) for _ in range(N)]}


def mostly_zero(rng):
    return {"arr": [rng.int(0, 1_000_000_000) if rng.int(1, 50) == 1 else 0 for _ in range(N)]}
