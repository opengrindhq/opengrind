# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.


def tall_grid(rng):
    # 1000 rows of 200 values: 200,000 cells.
    return {"grid": [[rng.int(1, 100000) for _ in range(200)] for _ in range(1000)]}


def wide_grid(rng):
    # 200 rows of 1000 values: 200,000 cells.
    return {"grid": [[rng.int(1, 100000) for _ in range(1000)] for _ in range(200)]}


def square_grid(rng):
    # 447 by 447 cells, close to the 200,000 cell budget.
    return {"grid": [[rng.int(1, 100000) for _ in range(447)] for _ in range(447)]}
