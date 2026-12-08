"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 300


def dense_grid(rng):
    return {"matrix": [["1" if rng.int(0, 99) < 97 else "0" for _ in range(N)] for _ in range(N)]}


def all_ones(rng):
    return {"matrix": [["1"] * N for _ in range(N)]}


def block_in_zeros(rng):
    # A 120 by 120 block of ones, placed somewhere in the grid, and nothing else.
    top = rng.int(0, 180)
    left = rng.int(0, 180)
    grid = [["0"] * N for _ in range(N)]
    for r in range(top, top + 120):
        for c in range(left, left + 120):
            grid[r][c] = "1"
    return {"matrix": grid}
