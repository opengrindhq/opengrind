# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.

N = 500


def max_random(rng):
    # Most strings are full length, so their first 500 characters are random and rarely repeat.
    strings = []
    for _ in range(N):
        length = N if rng.int(0, 2) > 0 else rng.int(1, N - 1)
        strings.append(''.join(chr(97 + rng.int(0, 2)) for _ in range(length)))
    return {'strings': strings}


def max_same(rng):
    # Every string is the same full-length word, so the answer is that word.
    base = ''.join(chr(97 + rng.int(0, 25)) for _ in range(N))
    return {'strings': [base for _ in range(N)]}


def max_short(rng):
    # Every string is one letter short of N, so nothing can lose a prefix.
    return {'strings': [''.join(chr(97 + rng.int(0, 25)) for _ in range(N - 1)) for _ in range(N)]}


def random_small(rng):
    n = rng.int(3, 6)
    strings = []
    for _ in range(n):
        length = rng.int(1, 6)
        strings.append(''.join(chr(97 + rng.int(0, 1)) for _ in range(length)))
    return {'strings': strings}
