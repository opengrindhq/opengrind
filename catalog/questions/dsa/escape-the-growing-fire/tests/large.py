"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def _grass(rows, cols):
    return [[0] * cols for _ in range(rows)]


def _scatter_walls(rng, grid, per_mille):
    rows, cols = len(grid), len(grid[0])
    for r in range(rows):
        for c in range(cols):
            if rng.int(0, 999) < per_mille:
                grid[r][c] = 2
    grid[0][0] = 0
    grid[rows - 1][cols - 1] = 0


def _pocket(rng, grid, depth):
    # A fire at the bottom of a one-cell-wide dead-end column under the start. It can only leave through
    # the start, so it follows the walker and the wait is limited by how far down the fire is.
    for r in range(1, depth + 1):
        grid[r][1] = 2
        grid[r][0] = 0
    grid[depth][0] = 1
    grid[depth + 1][0] = 2


def open_141_fire_behind(rng):
    grid = _grass(141, 141)
    _scatter_walls(rng, grid, 50)
    _pocket(rng, grid, rng.int(20, 60))
    return {"grid": grid}


def tall_300x66_fire_behind(rng):
    grid = _grass(300, 66)
    _scatter_walls(rng, grid, 90)
    _pocket(rng, grid, rng.int(60, 120))
    return {"grid": grid}


def sealed_fire_300x66(rng):
    # One fire walled into a small pocket, with scattered walls elsewhere: the answer is 10^9.
    grid = _grass(300, 66)
    _scatter_walls(rng, grid, 50)
    top = rng.int(150, 250)
    for r in range(top, top + 3):
        for c in range(30, 33):
            grid[r][c] = 2
    grid[top + 1][31] = 1
    return {"grid": grid}
