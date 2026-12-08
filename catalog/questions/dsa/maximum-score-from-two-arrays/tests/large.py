N = 100_000


def random_pair(rng):
    # Random a and b, with k in the middle of the range.
    return {'a': [rng.int(0, 100_000) for _ in range(N)], 'b': [rng.int(0, 100_000) for _ in range(N)], 'k': 50_000}


def random_single(rng):
    # Random a and b, with k at its smallest.
    return {'a': [rng.int(0, 100_000) for _ in range(N)], 'b': [rng.int(0, 100_000) for _ in range(N)], 'k': 1}


def full_max(rng):
    # Every value at the limit and k equal to n: the largest possible score, 10^15.
    return {'a': [100_000] * N, 'b': [100_000] * N, 'k': N}


def rising_pair(rng):
    # Both arrays rise together, so the best choice sits at the top end.
    return {'a': list(range(N)), 'b': list(range(N)), 'k': 30_000}
