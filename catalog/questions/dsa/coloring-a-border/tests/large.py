"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 50


def uniform_grid(rng):
    # Every square at the color limit, with the start in the middle: the whole inside stays put.
    return {"grid": [[1000] * N for _ in range(N)], "row": 25, "col": 25, "color": 1}


def random_grid(rng):
    grid = [[rng.int(1, 3) for _ in range(N)] for _ in range(N)]
    return {"grid": grid, "row": rng.int(0, N - 1), "col": rng.int(0, N - 1), "color": rng.int(1, 1000)}


def stripes_grid(rng):
    # Blocks of ten squares in three colors: one large group with many inside squares.
    grid = [[1 + (i // 10 + j // 10) % 3 for j in range(N)] for i in range(N)]
    return {"grid": grid, "row": 0, "col": 0, "color": 999}
