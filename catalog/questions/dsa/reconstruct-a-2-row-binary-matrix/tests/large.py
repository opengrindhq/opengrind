"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100000


def _random_rows(rng):
    top = [rng.int(0, 1) for _ in range(N)]
    bottom = [rng.int(0, 1) for _ in range(N)]
    colsum = [a + b for a, b in zip(top, bottom)]
    return top, bottom, colsum


def random_large(rng):
    # Two random rows, so a matrix exists by construction.
    top, bottom, colsum = _random_rows(rng)
    return {"upper": sum(top), "lower": sum(bottom), "colsum": colsum}


def random_large_short(rng):
    # The same columns, but the bottom row is one short: no matrix fits.
    top, bottom, colsum = _random_rows(rng)
    return {"upper": sum(top), "lower": sum(bottom) - 1, "colsum": colsum}


def all_twos_large(rng):
    # Every column is full, so both rows are all 1s.
    return {"upper": N, "lower": N, "colsum": [2] * N}
