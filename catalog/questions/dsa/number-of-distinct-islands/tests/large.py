"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 500


def all_land(rng):
    # Every cell is land: one island, one shape.
    return {"grid": [[1] * N for _ in range(N)]}


def random_grid(rng):
    # Land about half the time: thousands of islands of many shapes.
    return {"grid": [[rng.int(0, 1) for _ in range(N)] for _ in range(N)]}


def tiled_blocks(rng):
    # Identical two by two blocks, one blank row and column between them: every island has the same shape.
    grid = [[0] * N for _ in range(N)]
    for r in range(0, N - 1, 3):
        for c in range(0, N - 1, 3):
            for dr in range(2):
                for dc in range(2):
                    grid[r + dr][c + dc] = 1
    return {"grid": grid}
