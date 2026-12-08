"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

SIZE = 10


def _cell(rng):
    # About 30% empty, 60% fresh and 10% rotten.
    v = rng.int(0, 9)
    if v < 3:
        return 0
    return 2 if v == 9 else 1


def snake_corridor(rng):
    # One corridor of fresh oranges folded back and forth, so the rot has to crawl its whole length.
    grid = [[0] * SIZE for _ in range(SIZE)]
    for r in range(SIZE):
        if r % 2 == 0:
            grid[r] = [1] * SIZE
        else:
            grid[r][SIZE - 1 if (r // 2) % 2 == 0 else 0] = 1
    grid[0][0] = 2
    return {"grid": grid}


def scattered_rot(rng):
    return {"grid": [[_cell(rng) for _ in range(SIZE)] for _ in range(SIZE)]}


def walled_off(rng):
    # More empty cells, so many fresh oranges are cut off from every rotten one.
    def cell():
        v = rng.int(0, 9)
        if v < 5:
            return 0
        return 2 if v == 9 else 1
    return {"grid": [[cell() for _ in range(SIZE)] for _ in range(SIZE)]}


def full_corner(rng):
    # Every cell fresh and one rotten corner: the answer is the distance to the far corner.
    grid = [[1] * SIZE for _ in range(SIZE)]
    grid[0][0] = 2
    return {"grid": grid}
