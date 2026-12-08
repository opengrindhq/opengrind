"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_grid(rng):
    # Every cell is a fair coin flip: a 20 by 20 grid at the size limit.
    return {"grid": [[rng.int(0, 1) for _ in range(20)] for _ in range(20)]}


def checker_grid(rng):
    # Alternating cells: every row and every column is half ones, so most flip choices tie.
    return {"grid": [[(i + j) % 2 for j in range(20)] for i in range(20)]}


def sparse_grid(rng):
    # Mostly zeros: most columns want a flip, and the answer depends on which ones do.
    return {"grid": [[1 if rng.int(1, 5) == 1 else 0 for _ in range(20)] for _ in range(20)]}
