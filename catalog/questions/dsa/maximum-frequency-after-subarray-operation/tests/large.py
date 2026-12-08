"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_values(rng):
    return {"nums": [rng.int(1, 50) for _ in range(N)], "k": rng.int(1, 50)}


def alternating_target(rng):
    return {"nums": [50 if i % 2 == 0 else rng.int(1, 49) for i in range(N)], "k": 50}


def extreme_values(rng):
    return {"nums": [1 if rng.int(1, 4) == 1 else 50 for _ in range(N)], "k": 1}
