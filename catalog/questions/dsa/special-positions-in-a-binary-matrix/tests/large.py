"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

M = 100
N = 100


def sparse_grid(rng):
    # About one cell in a hundred holds a 1, so most ones are alone and some share a row or column.
    return {"mat": [[1 if rng.int(0, 99) == 0 else 0 for _ in range(N)] for _ in range(M)]}


def permutation_grid(rng):
    # One 1 in every row and every column, so every 1 is special.
    cols = list(range(N))
    rng.shuffle(cols)
    return {"mat": [[1 if cols[i] == j else 0 for j in range(N)] for i in range(M)]}


def all_ones(rng):
    # Every cell at the top of the range, so no row or column has a lone one.
    return {"mat": [[1] * N for _ in range(M)]}
