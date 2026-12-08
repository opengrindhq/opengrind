"""Generators for the random and large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and
returns the arguments by name. Expected outputs are computed by the build, never written here."""

LIMIT = 10**9


def small_grid(rng):
    n = rng.int(1, 5)
    return {"grid": [[rng.int(0, 20) for _ in range(n)] for _ in range(n)]}


def big_random(rng):
    n = 100
    return {"grid": [[rng.int(0, LIMIT) for _ in range(n)] for _ in range(n)]}


def big_full(rng):
    # Every cell at the limit: the largest possible score.
    n = 100
    return {"grid": [[LIMIT] * n for _ in range(n)]}


def big_sparse(rng):
    # Mostly zeros, with about one cell in fifty holding a large value.
    n = 100
    grid = []
    for _ in range(n):
        row = []
        for _ in range(n):
            row.append(rng.int(1, LIMIT) if rng.int(0, 49) == 0 else 0)
        grid.append(row)
    return {"grid": grid}
