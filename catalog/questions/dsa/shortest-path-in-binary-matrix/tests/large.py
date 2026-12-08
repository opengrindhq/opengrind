"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100


def open_field(rng):
    return {"grid": [[0] * N for _ in range(N)]}


def snake(rng):
    # Even rows are open. Odd rows are blocked except one connecting square, alternating sides,
    # so the only way across is a long winding route.
    grid = [[1] * N for _ in range(N)]
    for r in range(0, N, 2):
        grid[r] = [0] * N
    for r in range(1, N - 1, 2):
        grid[r][N - 1 if (r // 2) % 2 == 0 else 0] = 0
    grid[N - 1] = [0] * N
    return {"grid": grid}


def noise(rng):
    # About a third of the squares are blocked at random; both corners are kept open.
    grid = [[1 if rng.int(1, 100) <= 33 else 0 for _ in range(N)] for _ in range(N)]
    grid[0][0] = 0
    grid[N - 1][N - 1] = 0
    return {"grid": grid}
