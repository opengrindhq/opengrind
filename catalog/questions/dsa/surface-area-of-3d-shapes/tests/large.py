"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 50


def random_towers(rng):
    # A 50 by 50 grid of random heights from 0 to 50, so many towers touch and some cells are empty.
    return {"grid": [[rng.int(0, 50) for _ in range(N)] for _ in range(N)]}


def all_empty(rng):
    # A 50 by 50 grid with no cubes at all: the answer is 0.
    return {"grid": [[0] * N for _ in range(N)]}


def checkerboard(rng):
    # Tall towers of height 50 on every other cell, with empty cells between them.
    return {"grid": [[50 if (i + j) % 2 == 0 else 0 for j in range(N)] for i in range(N)]}
