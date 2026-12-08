"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

# The grid is fixed at 3 by 3, so the largest input is a full grid of random colors.


def random_grid(rng):
    return {"grid": [["B" if rng.int(0, 1) else "W" for _ in range(3)] for _ in range(3)]}


def random_grid_again(rng):
    return {"grid": [["B" if rng.int(0, 1) else "W" for _ in range(3)] for _ in range(3)]}
