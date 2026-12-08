"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 500
MINES = 5000


def random_mines(rng):
    cells = [(r, c) for r in range(N) for c in range(N)]
    return {"n": N, "mines": [[r, c] for r, c in rng.sample(cells, MINES)]}


def corner_mine(rng):
    # A single mine in the corner: almost the whole grid is ones, so the plus sign can be huge.
    return {"n": N, "mines": [[0, 0]]}


def cluster_mines(rng):
    # Every mine sits in the top twenty rows, leaving the rest of the grid full of ones.
    cells = [(r, c) for r in range(20) for c in range(N)]
    return {"n": N, "mines": [[r, c] for r, c in rng.sample(cells, MINES)]}
