N = 100_000


def random_row(rng):
    return {'head': [rng.int(-1_000_000, 1_000_000) for _ in range(N)]}


def max_last_row(rng):
    vals = [rng.int(-1_000_000, 999_999) for _ in range(N - 1)]
    vals.append(1_000_000)
    return {'head': vals}


def all_equal_row(rng):
    return {'head': [-1_000_000] * N}
