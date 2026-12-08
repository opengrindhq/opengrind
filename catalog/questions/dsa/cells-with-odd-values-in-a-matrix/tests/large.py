"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_full(rng):
    # A 50 by 50 grid with the largest number of picks.
    return {"m": 50, "n": 50, "indices": [[rng.int(0, 49), rng.int(0, 49)] for _ in range(100)]}


def random_shape(rng):
    m = rng.int(1, 50)
    n = rng.int(1, 50)
    return {"m": m, "n": n, "indices": [[rng.int(0, m - 1), rng.int(0, n - 1)] for _ in range(100)]}


def same_pick(rng):
    # One pick, repeated a hundred times, on a full-size grid.
    return {"m": 50, "n": 50, "indices": [[25, 25] for _ in range(100)]}
