"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 1000


def random_values(rng):
    return {"nums": [rng.int(1, 1000) for _ in range(N)], "target": rng.int(500, 1000)}


def all_ones(rng):
    # Every position is a 1, so the target of 1000 can only be reached by picking all of them.
    return {"nums": [1] * N, "target": 1000}


def all_twos(rng):
    # Every value is a 2: the best pick takes exactly half of them.
    return {"nums": [2] * N, "target": 1000}
