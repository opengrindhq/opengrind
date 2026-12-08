"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

SIZE = 10
BLOCK = [[8, 1, 6], [3, 5, 7], [4, 9, 2]]


def random_grid(rng):
    return {"grid": [[rng.int(0, 15) for _ in range(SIZE)] for _ in range(SIZE)]}


def planted_grid(rng):
    # Random values with one magic block hidden at a random place.
    grid = [[rng.int(0, 15) for _ in range(SIZE)] for _ in range(SIZE)]
    top, left = rng.int(0, SIZE - 3), rng.int(0, SIZE - 3)
    for r in range(3):
        for c in range(3):
            grid[top + r][left + c] = BLOCK[r][c]
    return {"grid": grid}


def tiled_magic(rng):
    # The magic block repeated in every direction, so each window starting at a multiple of 3 is magic.
    return {"grid": [[BLOCK[r % 3][c % 3] for c in range(SIZE)] for r in range(SIZE)]}


def all_fifteen_grid(rng):
    return {"grid": [[15] * SIZE for _ in range(SIZE)]}
