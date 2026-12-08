"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""

SIZE = 200


def random_grid(rng):
    return {"grid": [[rng.int(0, 1) for _ in range(SIZE)] for _ in range(SIZE)]}


def chess_max(rng):
    return {"grid": [[(r + c) % 2 for c in range(SIZE)] for r in range(SIZE)]}


def chess_max_flip(rng):
    grid = [[(r + c) % 2 for c in range(SIZE)] for r in range(SIZE)]
    grid[SIZE - 1][SIZE - 1] = 1
    return {"grid": grid}
