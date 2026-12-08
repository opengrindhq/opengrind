"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""


def random_grid(rng):
    cells = list(range(10000))
    chosen = rng.sample(cells, 1000)
    return {"points": [[v // 100, v % 100] for v in chosen]}


def two_columns(rng):
    points = [[0, y] for y in range(500)] + [[1, y] for y in range(500)]
    rng.shuffle(points)
    return {"points": points}


def one_column_long(rng):
    points = [[10000, 10 * i] for i in range(1000)]
    rng.shuffle(points)
    return {"points": points}
