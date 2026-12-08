"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

# The largest square grid that keeps the input under 200,000 cells.
N = 447


def random_grid(rng):
    return {"grid": [[rng.int(0, 1) for _ in range(N)] for _ in range(N)]}


def stripes(rng):
    # Even rows are all 1s, and the odd rows are 0s except the first column, which joins the stripes into
    # one long island. Almost every zero then touches that same island.
    return {"grid": [[1 if r % 2 == 0 or c == 0 else 0 for c in range(N)] for r in range(N)]}


def all_ones(rng):
    return {"grid": [[1] * N for _ in range(N)]}
