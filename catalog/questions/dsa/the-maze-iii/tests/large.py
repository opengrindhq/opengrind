"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected answers are computed by the build, never written here."""

N = 100
DIRECTIONS = [(-1, 0), (1, 0), (0, -1), (0, 1)]


def _maze(rng, density):
    # Border walls always; each inner cell is empty with the given percentage chance.
    grid = [[1] * N for _ in range(N)]
    for i in range(1, N - 1):
        for j in range(1, N - 1):
            if rng.int(1, 100) <= density:
                grid[i][j] = 0
    return grid


def _empty_cell(rng, grid, avoid=None):
    while True:
        cell = [rng.int(1, N - 2), rng.int(1, N - 2)]
        if grid[cell[0]][cell[1]] == 0 and cell != avoid:
            return cell


def _roll_end(grid, r, c, dr, dc):
    while 0 <= r + dr < N and 0 <= c + dc < N and grid[r + dr][c + dc] == 0:
        r, c = r + dr, c + dc
    return r, c


def _pick_pair(rng, grid):
    ball = _empty_cell(rng, grid)
    # A few random rolls from the ball, so the hole is usually somewhere the ball can reach.
    r, c = ball
    for _ in range(3):
        r, c = _roll_end(grid, r, c, *DIRECTIONS[rng.int(0, 3)])
    if [r, c] == ball:
        return {"maze": grid, "ball": ball, "hole": _empty_cell(rng, grid, avoid=ball)}
    return {"maze": grid, "ball": ball, "hole": [r, c]}


def random_maze(rng):
    return _pick_pair(rng, _maze(rng, 50))


def open_maze(rng):
    # No inner walls at all: the ball always stops at the edges of the maze.
    return _pick_pair(rng, _maze(rng, 100))


def sparse_maze(rng):
    return _pick_pair(rng, _maze(rng, 30))
