N = 100_000


def random_row(rng):
    return {'nums': [rng.int(-10_000, 10_000) for _ in range(N)]}


def rising_row(rng):
    return {'nums': [-10_000 + i * 20_000 // N for i in range(N)]}


def full_row(rng):
    return {'nums': [10_000] * N}
