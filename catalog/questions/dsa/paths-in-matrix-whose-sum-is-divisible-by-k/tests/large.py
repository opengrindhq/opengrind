"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_square(rng):
    # 223 by 224 cells, 49,952 in all: just under the limit of 5 * 10^4 cells.
    grid = [[rng.int(0, 100) for _ in range(224)] for _ in range(223)]
    return {"grid": grid, "k": rng.int(2, 50)}


def one_row(rng):
    # A single row of 50,000 cells: there is only one route, but the sums are long.
    return {"grid": [[rng.int(0, 100) for _ in range(50_000)]], "k": rng.int(2, 50)}


def twenty_zeros(rng):
    # Every route sums to zero, so all of them count: there are about 35 billion of them.
    return {"grid": [[0] * 20 for _ in range(20)], "k": 1}


def hundred_grid(rng):
    # Every value at the limit and k at its limit: each route sums to a multiple of 100, so all of them count.
    return {"grid": [[100] * 10 for _ in range(10)], "k": 50}
