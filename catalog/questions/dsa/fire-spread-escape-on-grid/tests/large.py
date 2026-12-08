"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 400


def random_grid(rng):
    # Scattered fire, about one cell in sixty.
    grid = [[0 if rng.int(1, 60) == 1 else 1 for _ in range(N)] for _ in range(N)]
    x = rng.int(0, N - 1)
    y = rng.int(0, N - 1)
    grid[x][y] = 1
    return {"grid": grid, "x": x, "y": y}


def open_field(rng):
    # One fire cell in the far corner. The bottom and right edges are 199 steps away but burn at second 199, so the answer is 200 steps to the top or left edge.
    grid = [[1] * N for _ in range(N)]
    grid[N - 1][N - 1] = 0
    return {"grid": grid, "x": 200, "y": 200}


def lone_fire(rng):
    # One fire cell at a random spot, the person at the centre.
    fr = rng.int(0, N - 1)
    fc = rng.int(0, N - 1)
    if fr == 200 and fc == 200:
        fr = 0
    grid = [[1] * N for _ in range(N)]
    grid[fr][fc] = 0
    return {"grid": grid, "x": 200, "y": 200}


def fire_wall_row(rng):
    # A full row of fire along the bottom, the person at the centre. Many fire cells, so each cell's
    # fire time by scanning costs 400 checks, and the person's search covers most of the grid first.
    grid = [[1] * N for _ in range(N)]
    grid[N - 1] = [0] * N
    return {"grid": grid, "x": 200, "y": 200}
