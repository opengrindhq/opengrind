N = 10 ** 15

# The last cell of the grid: the largest possible q.
def large_corner(rng):
    return {'n': N, 'q': 2 * N}

# The main diagonal: every row gives a cell.
def large_diagonal(rng):
    return {'n': N, 'q': N + 1}

# Random size and sum, kept inside the limits.
def large_random(rng):
    n = rng.int(10 ** 14, N)
    q = rng.int(2, 2 * n)
    return {'n': n, 'q': q}
