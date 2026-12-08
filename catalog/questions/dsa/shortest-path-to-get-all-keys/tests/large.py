"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def build(rng, rows, cols, nkeys, wall_pct, closed=False):
    # A grid with the start at the top-left corner, some walls, and one key and one lock for each key.
    grid = [["."] * cols for _ in range(rows)]
    if closed:
        grid[0][1] = "#"
        grid[1][0] = "#"
    cells = [(r, c) for r in range(rows) for c in range(cols) if (r, c) != (0, 0) and grid[r][c] == "."]
    rng.shuffle(cells)
    walls = len(cells) * wall_pct // 100
    for r, c in cells[:walls]:
        grid[r][c] = "#"
    free = cells[walls:]
    grid[0][0] = "@"
    for i in range(nkeys):
        kr, kc = free[2 * i]
        grid[kr][kc] = chr(97 + i)
        lr, lc = free[2 * i + 1]
        grid[lr][lc] = chr(65 + i)
    return ["".join(row) for row in grid]


def small_grid(rng):
    return {"grid": build(rng, 4, 5, 2, 25)}


def six_keys(rng):
    return {"grid": build(rng, 5, 6, 6, 20)}


def random_grid(rng):
    return {"grid": build(rng, 30, 30, 6, 20)}


def open_room(rng):
    return {"grid": build(rng, 30, 30, 6, 0)}


def sparse_walls(rng):
    return {"grid": build(rng, 30, 30, 5, 35)}


def walled_start(rng):
    return {"grid": build(rng, 30, 30, 4, 0, closed=True)}
