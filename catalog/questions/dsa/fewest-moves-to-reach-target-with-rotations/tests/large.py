"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name."""

N = 100


def _grid(rng, percent_blocked):
    grid = [[1 if rng.int(1, 100) <= percent_blocked else 0 for _ in range(N)] for _ in range(N)]
    grid[0][0] = grid[0][1] = 0
    return {"grid": grid}


def random_grid(rng):
    return _grid(rng, 25)


def sparse_grid(rng):
    return _grid(rng, 8)


def open_grid(rng):
    return {"grid": [[0] * N for _ in range(N)]}
