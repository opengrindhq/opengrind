"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

M = 100


def _grid(rng):
    return [[rng.int(-1000, 1000) for _ in range(M)] for _ in range(M)]


def random_grid(rng):
    # 100 by 100 cells, reshaped to 50 rows of 200.
    return {"mat": _grid(rng), "r": 50, "c": 200}


def random_square(rng):
    # The same shape back again, at the largest size.
    return {"mat": _grid(rng), "r": 100, "c": 100}


def random_no_fit(rng):
    # Far more cells wanted than the grid holds, so the original comes back.
    return {"mat": _grid(rng), "r": 299, "c": 299}
