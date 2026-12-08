"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_values(rng):
    return {"head": [rng.int(0, 100) for _ in range(N)], "k": rng.int(1, N)}


def first_and_last(rng):
    return {"head": [rng.int(0, 100) for _ in range(N)], "k": 1}


def middle(rng):
    return {"head": [rng.int(0, 100) for _ in range(N)], "k": 50_000}


def last_is_k(rng):
    return {"head": [rng.int(0, 100) for _ in range(N)], "k": N}
