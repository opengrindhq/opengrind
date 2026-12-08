"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""

N = 100


def all_doors(rng):
    return {"grid": [[1] * N for _ in range(N)]}


def random_grid(rng):
    return {"grid": [[1 if rng.int(0, 9) == 0 else 0 for _ in range(N)] for _ in range(N)]}


def corner_door(rng):
    grid = [[0] * N for _ in range(N)]
    grid[N - 1][N - 1] = 1
    return {"grid": grid}
