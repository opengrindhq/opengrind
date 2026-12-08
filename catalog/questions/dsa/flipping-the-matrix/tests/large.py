"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

N = 128
SIDE = 2 * N


def random_matrix(rng):
    return {"matrix": [[rng.int(0, 4096) for _ in range(SIDE)] for _ in range(SIDE)]}


def full_matrix(rng):
    # Every value at the limit: the largest possible answer.
    return {"matrix": [[4096] * SIDE for _ in range(SIDE)]}


def patterned_matrix(rng):
    # A fixed pattern that varies across both rows and columns.
    return {"matrix": [[(i * 131 + j * 71) % 4097 for j in range(SIDE)] for i in range(SIDE)]}


def small_random(rng):
    side = 2 * rng.int(1, 4)
    return {"matrix": [[rng.int(0, 4096) for _ in range(side)] for _ in range(side)]}
