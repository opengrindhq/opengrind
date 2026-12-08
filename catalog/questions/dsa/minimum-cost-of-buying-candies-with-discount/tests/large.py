"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100


def random_costs(rng):
    return {"cost": [rng.int(1, 100) for _ in range(N)]}


def all_max(rng):
    return {"cost": [100] * N}


def distinct_costs(rng):
    return {"cost": rng.sample(list(range(1, 101)), N)}
