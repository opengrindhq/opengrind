'''Generators for the large tests. Each takes the harness seeded rng and returns the arguments by name.'''

N = 100_000


def random_pair(rng):
    return {'a1': [rng.int(0, 1) for _ in range(N)], 'a2': [rng.int(0, 1) for _ in range(N)]}


def near_copy(rng):
    # a2 agrees with a1 except for rare flips, so long balanced spans exist.
    a1 = [rng.int(0, 1) for _ in range(N)]
    a2 = [x if rng.int(0, 999) else 1 - x for x in a1]
    return {'a1': a1, 'a2': a2}


def full_ones(rng):
    # Every value at its limit on the first array and the second array alike.
    return {'a1': [1] * N, 'a2': [1] * N}
