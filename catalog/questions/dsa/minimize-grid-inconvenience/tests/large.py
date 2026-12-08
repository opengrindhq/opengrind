# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.

N = 300


def random_grid(rng):
    grid = [[1 if rng.int(1, 100) <= 4 else 0 for _ in range(N)] for _ in range(N)]
    grid[rng.int(0, N - 1)][rng.int(0, N - 1)] = 1
    return {"grid": grid}


def single_center(rng):
    grid = [[0] * N for _ in range(N)]
    grid[rng.int(0, N - 1)][rng.int(0, N - 1)] = 1
    return {"grid": grid}


def ones_on_row(rng):
    row = rng.int(0, N - 1)
    grid = [[1 if r == row else 0 for _ in range(N)] for r in range(N)]
    return {"grid": grid}
