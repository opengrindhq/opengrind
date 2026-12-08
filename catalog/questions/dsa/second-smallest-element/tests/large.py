N = 100_000


def random_values(rng):
    return {'nums': [rng.int(-10**9, 10**9) for _ in range(N)]}


def descending_row(rng):
    # Strictly falling by 7, so the smallest two sit at the far end.
    return {'nums': [10**9 - 7 * i for i in range(N)]}


def min_pair_row(rng):
    # Two copies of the smallest possible value, hidden among random ones.
    vals = [rng.int(-10**9, 10**9) for _ in range(N - 2)]
    vals += [-10**9, -10**9]
    rng.shuffle(vals)
    return {'nums': vals}
