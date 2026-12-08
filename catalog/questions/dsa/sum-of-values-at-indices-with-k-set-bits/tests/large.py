"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 1000


def random_values(rng):
    return {"nums": [rng.int(1, 100000) for _ in range(N)], "k": rng.int(0, 10)}


def all_at_limit(rng):
    return {"nums": [100000] * N, "k": 3}


def random_k_four_or_five(rng):
    return {"nums": [rng.int(1, 100000) for _ in range(N)], "k": rng.int(4, 5)}
