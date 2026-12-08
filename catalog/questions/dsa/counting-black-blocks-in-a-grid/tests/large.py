"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def scatter_large(rng):
    # Ten thousand black cells spread over a grid of a hundred thousand by a hundred thousand.
    m = n = 100000
    cells = rng.sample(range(m * n), 10000)
    return {"m": m, "n": n, "coordinates": [[c // n, c % n] for c in cells]}


def dense_block_large(rng):
    # Ten thousand black cells in a small grid, so many blocks hold several black cells.
    m = n = 200
    cells = rng.sample(range(m * n), 10000)
    return {"m": m, "n": n, "coordinates": [[c // n, c % n] for c in cells]}


def line_large(rng):
    # Two rows, a hundred thousand columns long: the black cells sit near the grid's edge.
    m, n = 2, 100000
    cells = rng.sample(range(m * n), 10000)
    return {"m": m, "n": n, "coordinates": [[c // n, c % n] for c in cells]}
