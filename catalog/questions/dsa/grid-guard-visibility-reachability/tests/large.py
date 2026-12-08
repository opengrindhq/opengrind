# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.

N = 300


def random_grid(rng):
    # One third each of empty cells, blocks and guards, so most cells are seen.
    grid = [[rng.int(0, 2) for _ in range(N)] for _ in range(N)]
    return {'grid': grid, 'target_row': rng.int(0, N - 1), 'target_col': rng.int(0, N - 1)}


def cross_guard(rng):
    # One guard in the middle area on an open grid: its row and column are seen, splitting the safe cells into quadrants.
    r = rng.int(1, N - 2)
    c = rng.int(1, N - 2)
    grid = [[0] * N for _ in range(N)]
    grid[r][c] = 2
    return {'grid': grid, 'target_row': rng.int(0, N - 1), 'target_col': rng.int(0, N - 1)}


def all_guards(rng):
    # Every cell is a guard: the largest values, and no safe corner at all.
    grid = [[2] * N for _ in range(N)]
    return {'grid': grid, 'target_row': rng.int(0, N - 1), 'target_col': rng.int(0, N - 1)}
