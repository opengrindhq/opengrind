"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def corner_max(rng):
    return {"m": 50, "n": 50, "max_move": 50, "start_row": 0, "start_column": 0}


def center_max(rng):
    return {"m": 50, "n": 50, "max_move": 50, "start_row": 24, "start_column": 24}


def random_max(rng):
    return {"m": 50, "n": 50, "max_move": 50, "start_row": rng.int(0, 49), "start_column": rng.int(0, 49)}


def random_mid(rng):
    m, n = rng.int(2, 30), rng.int(2, 30)
    return {"m": m, "n": n, "max_move": rng.int(1, 30), "start_row": rng.int(0, m - 1), "start_column": rng.int(0, n - 1)}
