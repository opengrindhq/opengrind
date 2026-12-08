"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100


def random_grid(rng):
    return {"grid": [[rng.int(0, 1) for _ in range(N)] for _ in range(N)]}


def corner_land(rng):
    # A single land cell in the corner, so the farthest water is the opposite corner.
    grid = [[0] * N for _ in range(N)]
    grid[0][0] = 1
    return {"grid": grid}


def sparse_land(rng):
    # About one cell in 64 is land, so long stretches of water sit far from any land.
    return {"grid": [[1 if rng.int(0, 63) == 0 else 0 for _ in range(N)] for _ in range(N)]}
