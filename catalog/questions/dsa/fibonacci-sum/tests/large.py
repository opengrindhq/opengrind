'''Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.'''


def random_pair(rng):
    a = rng.int(0, 10 ** 9)
    b = rng.int(0, 10 ** 9)
    return {'n': min(a, b), 'm': max(a, b)}


def random_small(rng):
    n = rng.int(0, 500)
    m = rng.int(n, 500)
    return {'n': n, 'm': m}


def random_wide_start(rng):
    n = rng.int(0, 500_000_000)
    m = rng.int(500_000_001, 1_000_000_000)
    return {'n': n, 'm': m}


def top_random(rng):
    n = rng.int(999_000_000, 999_999_999)
    m = rng.int(n, 1_000_000_000)
    return {'n': n, 'm': m}
