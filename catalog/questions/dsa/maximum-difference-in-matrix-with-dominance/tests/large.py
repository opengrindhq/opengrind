N = 100


def random_matrix(rng):
    return {"mat": [[rng.int(-100000, 100000) for _ in range(N)] for _ in range(N)]}


def corner_extremes(rng):
    # Every cell at the top limit except the top-left, which is at the bottom limit: the answer is 200000.
    mat = [[100000] * N for _ in range(N)]
    mat[0][0] = -100000
    return {"mat": mat}


def small_values(rng):
    # Only seven distinct values, so many cells repeat.
    return {"mat": [[rng.int(-3, 3) for _ in range(N)] for _ in range(N)]}
