"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_rows(rng):
    # Ten thousand rows of five random cells: a balanced pair is almost always there.
    return {"grid": [[rng.int(0, 1) for _ in range(5)] for _ in range(10000)]}


def heavy_rows(rng):
    # Every row has at least three ones among five columns. Any two rows share a column, and a
    # bigger set puts more than half its rows' ones into each column, so no balanced set exists.
    grid = []
    for _ in range(10000):
        ones = rng.sample(list(range(5)), rng.int(3, 5))
        grid.append([1 if j in ones else 0 for j in range(5)])
    return {"grid": grid}


def zero_last(rng):
    # Every row is full except the last, which is empty: the answer is that last row alone.
    return {"grid": [[1, 1, 1, 1, 1] for _ in range(9999)] + [[0, 0, 0, 0, 0]]}
