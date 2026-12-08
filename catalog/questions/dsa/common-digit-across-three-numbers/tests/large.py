# Generators for the random hidden tests. Each takes the seeded rng and returns the arguments by name.

def _digits(n):
    return {n // 100, n // 10 % 10, n % 10}


def _valid(a, b, c):
    return len(_digits(a) & _digits(b) & _digits(c)) <= 1


def random_triple(rng):
    while True:
        a = rng.int(100, 999)
        b = rng.int(100, 999)
        c = rng.int(100, 999)
        if _valid(a, b, c):
            return {'a': a, 'b': b, 'c': c}


def high_triple(rng):
    # Values from 900 to 999: every number starts with 9, so the answer is always 9.
    while True:
        a = rng.int(900, 999)
        b = rng.int(900, 999)
        c = rng.int(900, 999)
        if _valid(a, b, c):
            return {'a': a, 'b': b, 'c': c}
