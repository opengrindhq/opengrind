"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

N = 300


def all_ones(rng):
    # Every cell is 1: the most squares the grid can hold.
    return {"matrix": [[1] * N for _ in range(N)]}


def random_grid(rng):
    return {"matrix": [[rng.int(0, 1) for _ in range(N)] for _ in range(N)]}


def tall_grid(rng):
    # One column, 300 rows: the squares are all side 1.
    return {"matrix": [[rng.int(0, 1)] for _ in range(N)]}
