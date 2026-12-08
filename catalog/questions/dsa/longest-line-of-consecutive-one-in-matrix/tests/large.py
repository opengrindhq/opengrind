"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def _random_grid(rng, m, n, ones_per_thousand):
    return [[1 if rng.int(1, 1000) <= ones_per_thousand else 0 for _ in range(n)] for _ in range(m)]


def random_grid(rng):
    # About half the cells are one, so the lines are short and scattered.
    return {"mat": _random_grid(rng, 100, 100, 500)}


def one_row(rng):
    # One row of 10,000 ones: the longest line is the whole row.
    return {"mat": [[1] * 10_000]}


def all_ones(rng):
    # Every cell is one: every row, column and diagonal is a line.
    return {"mat": [[1] * 100 for _ in range(100)]}


def anti_band(rng):
    # Sparse random ones, plus a full anti-diagonal of 100 ones that is the longest line.
    mat = [[1 if rng.int(1, 10) == 1 else 0 for _ in range(100)] for _ in range(100)]
    for i in range(100):
        mat[i][99 - i] = 1
    return {"mat": mat}
