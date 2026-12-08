"""Generators for the tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns the
arguments by name. Expected outputs are computed by the build, never written here."""


def small_random(rng):
    x = rng.int(2, 9)
    base = rng.int(1, x)
    rows, cols = rng.int(2, 5), rng.int(2, 6)
    return {"grid": [[base + x * rng.int(0, 6) for _ in range(cols)] for _ in range(rows)], "x": x}


def small_mixed(rng):
    rows, cols = rng.int(2, 4), rng.int(2, 4)
    return {"grid": [[rng.int(1, 40) for _ in range(cols)] for _ in range(rows)], "x": rng.int(2, 6)}


def wide_random(rng):
    # 316 by 316 cells. With x = 1 every grid can be made uniform, and the values span the whole range.
    return {"grid": [[rng.int(1, 10_000) for _ in range(316)] for _ in range(316)], "x": 1}


def same_remainder(rng):
    # Every cell leaves the same remainder, so the grid can always be made uniform. 100 rows of 1,000 cells.
    x = 7
    base = rng.int(1, 6)
    top = (10_000 - base) // x
    values = [base + x * rng.int(0, top) for _ in range(100_000)]
    return {"grid": [values[r * 1000:(r + 1) * 1000] for r in range(100)], "x": x}


def extreme_split(rng):
    # Two values only, at the top and the bottom of the range, with x at its largest: one row of 100,000 cells.
    values = [10_000] * 50_000 + [1] * 50_000
    rng.shuffle(values)
    return {"grid": [values], "x": 9_999}
