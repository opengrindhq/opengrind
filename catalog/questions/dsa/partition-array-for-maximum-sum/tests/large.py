"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 500
TOP = 10**9


def random_values(rng):
    return {"arr": [rng.int(0, TOP) for _ in range(N)], "k": rng.int(200, N)}


def all_max_values(rng):
    return {"arr": [TOP] * N, "k": N}


def random_single_pieces(rng):
    return {"arr": [rng.int(0, TOP) for _ in range(N)], "k": 1}
