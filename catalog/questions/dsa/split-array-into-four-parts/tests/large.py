N = 100000


def random_big(rng):
    return {'nums': [rng.int(-10 ** 9, 10 ** 9) for _ in range(N)]}


def descending_big(rng):
    # Strictly decreasing from N down to 1.
    return {'nums': [N - i for i in range(N)]}
