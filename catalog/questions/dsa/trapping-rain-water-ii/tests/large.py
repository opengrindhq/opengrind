"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

M = 200
N = 200
TOP = 20_000


def flat_max(rng):
    # Every cell at the limit: no cell is lower than its neighbours, so nothing is held.
    return {"height_map": [[TOP] * N for _ in range(M)]}


def deep_bowl(rng):
    # A rim at the limit around a floor of zeros: the floor fills to the rim, the largest total possible.
    return {"height_map": [[TOP if r in (0, M - 1) or c in (0, N - 1) else 0 for c in range(N)] for r in range(M)]}


def random_grid(rng):
    return {"height_map": [[rng.int(0, TOP) for _ in range(N)] for _ in range(M)]}


def snake_pool(rng):
    # A winding corridor of zeros walled in by tall cells. Its only way out is a low exit at the far end, so the
    # water level has to travel back against the order a row-by-row pass visits the cells.
    grid = [[TOP] * N for _ in range(M)]
    for k in range(99):
        r = 1 + 2 * k
        for c in range(1, N - 1):
            grid[r][c] = 0
        if k < 98:
            grid[r + 1][N - 2 if k % 2 == 0 else 1] = 0
    grid[198][198] = 0
    grid[199][198] = 10_000
    return {"height_map": grid}
