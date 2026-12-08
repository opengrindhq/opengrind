"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

N = 1000


def random_matrix(rng):
    return {"matrix": [[rng.int(-100, 100) for _ in range(N)] for _ in range(N)]}


def diagonal_matrix(rng):
    # Diagonal 0/1 entries: the product equals the matrix, so every row must be checked.
    return {"matrix": [[rng.int(0, 1) if i == j else 0 for j in range(N)] for i in range(N)]}


def zero_matrix(rng):
    return {"matrix": [[0] * N for _ in range(N)]}
