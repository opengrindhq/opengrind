N = 100_000


def random_row(rng):
    return {'nums': [rng.int(-10_000, 10_000) for _ in range(N)]}


def rising_row(rng):
    # Values climb from -10,000 to just under 10,000, so the order is sorted and the sum is not trivial.
    return {'nums': [-10_000 + i * 20_000 // N for i in range(N)]}


def full_row(rng):
    # Every element at the limit: the largest possible sum, 99,999 times 10,000 plus one more 10,000.
    return {'nums': [10_000] * N}
