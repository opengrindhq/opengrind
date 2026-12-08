# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.
# The matrix is 200 rows by 200 columns, the limit in the statement.


def random_matrix(rng):
    return {"mat": [[rng.int(0, 1) for _ in range(200)] for _ in range(200)]}


def full_matrix(rng):
    # Every student likes every job, so every student can be placed.
    return {"mat": [[1 for _ in range(200)] for _ in range(200)]}


def sparse_matrix(rng):
    # About one cell in ten is a 1, so many students compete for few jobs.
    return {"mat": [[1 if rng.int(0, 9) == 0 else 0 for _ in range(200)] for _ in range(200)]}
