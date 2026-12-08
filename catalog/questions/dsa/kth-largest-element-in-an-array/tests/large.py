"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_values(rng):
    return {"nums": [rng.int(-10_000, 10_000) for _ in range(N)], "k": rng.int(1, N)}


def all_equal(rng):
    return {"nums": [10_000] * N, "k": rng.int(1, N)}


def smallest_wanted(rng):
    return {"nums": [rng.int(-10_000, 10_000) for _ in range(N)], "k": N}
