"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

M = 50
N = 50


def random_square(rng):
    grid = [[1 if rng.int(1, 100) <= 35 else 0 for _ in range(N)] for _ in range(M)]
    return {"grid": grid, "health": rng.int(1, 100)}


def full_unsafe(rng):
    # Every cell unsafe: the walk costs 99 health, so health 100 (the most allowed) is just enough.
    return {"grid": [[1] * N for _ in range(M)], "health": 100}


def alternating(rng):
    # A checkerboard of safe and unsafe cells: every walk covers 99 cells and exactly 49 of them are unsafe, so health 50 just suffices.
    return {"grid": [[(i + j) % 2 for j in range(N)] for i in range(M)], "health": 50}


def long_row(rng):
    # One row of 50 cells, safe or unsafe at random, with a random health up to the most allowed for it.
    return {"grid": [[rng.int(0, 1) for _ in range(N)]], "health": rng.int(1, 51)}
