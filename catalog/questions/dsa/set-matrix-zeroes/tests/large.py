"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

M = 200
N = 200
LOW = -2_147_483_648
HIGH = 2_147_483_647


def random_max(rng):
    # About one cell in a hundred is zero; the rest span the whole 32-bit range.
    return {"matrix": [[0 if rng.int(0, 99) == 0 else rng.int(LOW, HIGH) for _ in range(N)] for _ in range(M)]}


def corner_zero_max(rng):
    # No zero except the bottom-right corner, so only the last row and last column are cleared.
    grid = [[rng.int(1, 1_000) for _ in range(N)] for _ in range(M)]
    grid[M - 1][N - 1] = 0
    return {"matrix": grid}


def top_row_zero_max(rng):
    # Zeros only in the first row, the case that the first row and column must remember.
    grid = [[rng.int(1, 1_000) for _ in range(N)] for _ in range(M)]
    for j in range(0, N, 37):
        grid[0][j] = 0
    return {"matrix": grid}
