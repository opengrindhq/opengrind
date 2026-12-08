"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""

SIZE = 500
TALL_COLS = 40


def random_matrix(rng):
    # 500 rows and 40 columns of random values: rank 40.
    return {"matrix": [[rng.int(-10_000, 10_000) for _ in range(TALL_COLS)] for _ in range(SIZE)]}


def low_rank_matrix(rng):
    # Three random factors multiplied out: the rank is 3 or less, however large the matrix.
    a = [[rng.int(-3, 3) for _ in range(3)] for _ in range(SIZE)]
    b = [[rng.int(-3, 3) for _ in range(SIZE)] for _ in range(3)]
    return {"matrix": [[sum(a[i][k] * b[k][j] for k in range(3)) for j in range(SIZE)] for i in range(SIZE)]}


def full_matrix(rng):
    # Every entry at the upper limit: all rows are equal, so the rank is 1.
    return {"matrix": [[10_000] * SIZE for _ in range(SIZE)]}
