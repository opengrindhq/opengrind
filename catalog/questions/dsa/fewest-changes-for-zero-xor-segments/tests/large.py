"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 2000


def random_k1(rng):
    # One window covering everything: every value must be zeroed or matched.
    return {"nums": [rng.int(0, 1023) for _ in range(N)], "k": 1}


def random_k37(rng):
    return {"nums": [rng.int(0, 1023) for _ in range(N)], "k": 37}


def random_k2000(rng):
    # One window of the full length: each position is its own group.
    return {"nums": [rng.int(0, 1023) for _ in range(N)], "k": 2000}
