"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""

N = 20


def random_grid(rng):
    grid = [[1 if rng.int(1, 100) <= 25 else 0 for _ in range(N)] for _ in range(N)]
    r = rng.int(0, N - 1)
    c = rng.int(0, N - 1)
    grid[r][c] = 0
    return {"grid": grid, "start_row": r, "start_col": c, "k": 1000}


def corner_walk(rng):
    # Open grid, start in the far corner, odd step count: no closed walk can exist.
    return {"grid": [[0] * N for _ in range(N)], "start_row": N - 1, "start_col": N - 1, "k": 999}


def max_steps(rng):
    # A lattice of obstacles, start in the middle, the longest walk allowed.
    grid = [[1 if (r * 7 + c * 3) % 11 == 0 else 0 for c in range(N)] for r in range(N)]
    return {"grid": grid, "start_row": 10, "start_col": 10, "k": 1000}
