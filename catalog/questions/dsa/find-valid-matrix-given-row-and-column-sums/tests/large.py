"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 500


def random_square(rng):
    # A random 500 x 500 matrix; its own row and column totals are the input, so the sums always agree.
    rows = [0] * N
    cols = [0] * N
    for i in range(N):
        for j in range(N):
            value = rng.int(0, 300)
            rows[i] += value
            cols[j] += value
    return {"row_sum": rows, "col_sum": cols}


def one_row(rng):
    # One row holding the whole limit, split evenly over 500 columns.
    return {"row_sum": [100_000_000], "col_sum": [200_000] * N}


def one_column(rng):
    return {"row_sum": [200_000] * N, "col_sum": [100_000_000]}
