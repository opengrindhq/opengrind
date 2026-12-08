"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def _values(rng, count):
    return [rng.int(0, 1000) for _ in range(count)]


def wide_row(rng):
    # One row of 100,000 cells, with a value for every cell.
    return {"m": 1, "n": 100_000, "head": _values(rng, 100_000)}


def tall_column(rng):
    # One column of 100,000 cells; the list stops at a random point.
    return {"m": 100_000, "n": 1, "head": _values(rng, rng.int(1, 100_000))}


def square_block(rng):
    # The largest square grid that fits the limit, 316 by 316, with 99,856 values.
    return {"m": 316, "n": 316, "head": _values(rng, 316 * 316)}


def rect_full(rng):
    # 250 by 400 cells: exactly 100,000, so every cell gets a value and no -1 is left.
    return {"m": 250, "n": 400, "head": _values(rng, 100_000)}
