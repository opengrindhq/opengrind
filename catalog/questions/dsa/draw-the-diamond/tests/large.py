# Generators for the large tests. Each takes the seeded rng and returns the arguments by name.


def big_grid(rng):
    return {"cases": [[100, 100, 10]]}


def tall_column(rng):
    return {"cases": [[100, 1, 10]]}


def wide_row(rng):
    return {"cases": [[1, 100, 1]]}


def random_cases(rng):
    return {"cases": [[rng.int(1, 100), rng.int(1, 100), rng.int(1, 10)] for _ in range(10)]}
