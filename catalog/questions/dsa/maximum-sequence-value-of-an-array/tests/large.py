"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 400


def long_random_k1(rng):
    return {"nums": [rng.int(1, 127) for _ in range(N)], "k": 1}


def long_random_k3(rng):
    return {"nums": [rng.int(1, 127) for _ in range(N)], "k": 3}


def long_random_k40(rng):
    return {"nums": [rng.int(1, 127) for _ in range(N)], "k": 40}
