"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 30_000


def random_square(rng):
    return {"m": N, "n": N, "k": rng.int(1, N * N)}


def tall_thin(rng):
    # Many rows, two columns: the answer stays small, so the scan over values is long.
    return {"m": N, "n": 2, "k": rng.int(1, 2 * N)}


def whole_table(rng):
    # The last cell of the largest grid: the answer is the largest product.
    return {"m": N, "n": N, "k": N * N}
