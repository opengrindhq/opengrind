'''Generators for the large tests. Each takes the seeded rng and returns the arguments by name.'''

N = 10_000


def random_counts(rng):
    return {'counts': [rng.int(0, 1_000_000_000) for _ in range(N)], 'k': rng.int(0, 1_000_000_000)}


def all_max(rng):
    return {'counts': [1_000_000_000] * N, 'k': 0}


def ascending_counts(rng):
    return {'counts': [i * 100_000 for i in range(N)], 'k': rng.int(0, 1_000_000_000)}
