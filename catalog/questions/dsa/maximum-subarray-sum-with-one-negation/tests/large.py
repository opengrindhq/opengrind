N = 100_000


def random_row(rng):
    return {'nums': [rng.int(-10000, 10000) for _ in range(N)]}


def rising_row(rng):
    # Values climb from -10000 toward 10000, so the best piece is the non-negative upper half plus one negated -1 just before it.
    return {'nums': [i * 20000 // N - 10000 for i in range(N)]}


def all_negative_row(rng):
    # Every value is negative, so the best answer is one negated element alone.
    return {'nums': [rng.int(-10000, -1) for _ in range(N)]}
