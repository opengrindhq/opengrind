N = 100_000


def random_row(rng):
    return {'nums': [rng.int(0, 10_000) for _ in range(N)]}


def rising_row(rng):
    # Values climb steadily, so the best picks sit near the end of the row.
    return {'nums': [i * 10_000 // N for i in range(N)]}


def full_row(rng):
    # Every value at the limit, so many choices tie.
    return {'nums': [10_000] * N}


def odd_row(rng):
    # One fewer position, so the circle has an odd count.
    return {'nums': [rng.int(0, 10_000) for _ in range(99_999)]}
