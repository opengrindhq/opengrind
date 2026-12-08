"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 300
LOW = -10**9
HIGH = 10**9


def _rising_grid(rng):
    # Each cell is the 2D prefix sum of random positive steps, so every row and every column rises.
    steps = [[rng.int(1, 3000) for _ in range(N)] for _ in range(N)]
    sums = [[0] * N for _ in range(N)]
    for i in range(N):
        for j in range(N):
            up = sums[i - 1][j] if i else 0
            left = sums[i][j - 1] if j else 0
            corner = sums[i - 1][j - 1] if i and j else 0
            sums[i][j] = up + left - corner + steps[i][j]
    return [[LOW + v for v in line] for line in sums]


def grid_random(rng):
    grid = _rising_grid(rng)
    row, col = rng.int(0, N - 1), rng.int(0, N - 1)
    return {"matrix": grid, "target": grid[row][col]}


def grid_random_miss(rng):
    grid = _rising_grid(rng)
    present = set(v for line in grid for v in line)
    target = rng.int(LOW, HIGH)
    while target in present:
        target = rng.int(LOW, HIGH)
    return {"matrix": grid, "target": target}


def grid_limits(rng):
    # Every step along a row or a column adds the same amount, so the values run from -10^9 up to
    # just under 10^9 with no gaps the size of a step.
    step = 3344481
    grid = [[LOW + (i + j) * step for j in range(N)] for i in range(N)]
    row, col = rng.int(0, N - 1), rng.int(0, N - 1)
    return {"matrix": grid, "target": grid[row][col]}
