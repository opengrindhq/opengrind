# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.
# Expected outputs are computed by the build, never written here.

N = 10_000
M = 20


def random_matrix(rng):
    matrix = [[rng.int(0, 1) for _ in range(M)] for _ in range(N)]
    return {"matrix": matrix, "k": rng.int(0, 25)}


def pooled_matrix(rng):
    # Four random patterns; every row is one of them, so many rows repeat.
    pool = [[rng.int(0, 1) for _ in range(M)] for _ in range(4)]
    matrix = [list(pool[rng.int(0, 3)]) for _ in range(N)]
    return {"matrix": matrix, "k": rng.int(0, 20)}


def full_ones(rng):
    # Every cell is 1 and k is at the limit, which is even: every row counts.
    return {"matrix": [[1] * M for _ in range(N)], "k": 1_000_000_000}
