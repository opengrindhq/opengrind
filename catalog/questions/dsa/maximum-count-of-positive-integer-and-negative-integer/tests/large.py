"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 2000


def random_block(rng):
    return {"nums": sorted(rng.int(-2000, 2000) for _ in range(N))}


def negative_heavy(rng):
    negatives = sorted(rng.int(-2000, -1) for _ in range(1500))
    rest = sorted(rng.int(0, 2000) for _ in range(N - 1500))
    return {"nums": negatives + rest}


def positive_heavy(rng):
    negatives = sorted(rng.int(-2000, -1) for _ in range(100))
    positives = sorted(rng.int(1, 2000) for _ in range(N - 100))
    return {"nums": negatives + positives}
