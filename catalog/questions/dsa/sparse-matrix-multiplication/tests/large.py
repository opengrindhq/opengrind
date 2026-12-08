"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the call sequence. Expected outputs are computed by the build, never written here."""


def _matrix(rng, rows, cols, one_in):
    return [[rng.int(-100, 100) if rng.int(0, one_in - 1) == 0 else 0 for _ in range(cols)] for _ in range(rows)]


def dense_100(rng):
    return {"mat1": _matrix(rng, 100, 100, 1), "mat2": _matrix(rng, 100, 100, 1)}


def sparse_100(rng):
    return {"mat1": _matrix(rng, 100, 100, 20), "mat2": _matrix(rng, 100, 100, 20)}


def rectangular_100(rng):
    return {"mat1": _matrix(rng, 100, 100, 3), "mat2": _matrix(rng, 100, 37, 3)}
