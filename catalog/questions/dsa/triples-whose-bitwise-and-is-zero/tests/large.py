"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 1000


def random_values(rng):
    return {"nums": [rng.int(0, 65535) for _ in range(N)]}


def all_max(rng):
    # Every value at the limit: every AND is 65535, so no triple counts.
    return {"nums": [65535] * N}


def sparse_values(rng):
    # About half the values are 0, so any triple touching a zero counts.
    return {"nums": [0 if rng.int(0, 1) == 0 else rng.int(1, 65535) for _ in range(N)]}
