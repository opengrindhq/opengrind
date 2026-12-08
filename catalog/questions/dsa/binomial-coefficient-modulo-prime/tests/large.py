# Generators for the large tests. Each takes the seeded rng and returns the arguments by name.

PRIMES = [998244353, 1000000007, 999999937]


def random_pair(rng):
    n = rng.int(90000, 99990)
    r = rng.int(0, n)
    return {'n': n, 'r': r, 'p': PRIMES[rng.int(0, 2)]}


def half_row(rng):
    return {'n': 100000, 'r': 50000, 'p': 998244353}


def almost_full(rng):
    return {'n': 100000, 'r': 99999, 'p': 1000000007}
