"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

N = 100


def _wander(rng, grid, top, left, size, steps):
    # A path of land cells that wanders inside one square of the grid. Each new cell is next to the one before,
    # so the cells all belong to one island.
    r, c = rng.int(top, top + size - 1), rng.int(left, left + size - 1)
    grid[r][c] = 1
    for _ in range(steps):
        dr, dc = [(0, 1), (1, 0), (0, -1), (-1, 0)][rng.int(0, 3)]
        if top <= r + dr < top + size and left <= c + dc < left + size:
            r, c = r + dr, c + dc
            grid[r][c] = 1
    return grid


def serpentine_and_far_dot(rng):
    # A winding island: rows of land joined end to end, with water between the rows. Every land cell touches water,
    # so a search from each cell has to spread across most of the grid before it reaches the lone cell far away.
    grid = [[0] * N for _ in range(N)]
    for r in range(0, 50, 2):
        for c in range(50):
            grid[r][c] = 1
    for r in range(1, 50, 2):
        grid[r][49 if (r // 2) % 2 == 0 else 0] = 1
    grid[N - 1][N - 1] = 1
    return {"grid": grid}


def far_corners(rng):
    grid = [[0] * N for _ in range(N)]
    grid[0][0] = 1
    grid[N - 1][N - 1] = 1
    return {"grid": grid}


def ring_and_dot(rng):
    # A full border of land, with a single cell in the middle that sits well away from it.
    grid = [[0] * N for _ in range(N)]
    for i in range(N):
        grid[0][i] = grid[N - 1][i] = grid[i][0] = grid[i][N - 1] = 1
    grid[50][50] = 1
    return {"grid": grid}


def top_row_and_corner(rng):
    grid = [[0] * 10 for _ in range(10)]
    for c in range(10):
        grid[0][c] = 1
    grid[9][0] = 1
    return {"grid": grid}
