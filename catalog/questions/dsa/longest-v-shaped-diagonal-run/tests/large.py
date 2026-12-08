"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 500


def random_grid(rng):
    return {"grid": [[rng.int(0, 2) for _ in range(N)] for _ in range(N)]}


def sparse_ones(rng):
    # Mostly 0 and 2, so long alternating runs exist, with a 1 about once in a hundred cells.
    return {"grid": [[1 if rng.int(0, 99) == 0 else 2 * rng.int(0, 1) for _ in range(N)] for _ in range(N)]}


def all_ones(rng):
    return {"grid": [[1] * N for _ in range(N)]}
