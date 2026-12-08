# Generators for the random and large tests. Each takes the harness's seeded rng and returns the arguments by name.

def short_random(rng):
    return {'a': [rng.int(0, 10**9) for _ in range(rng.int(1, 6))], 'b': [rng.int(0, 10**9) for _ in range(rng.int(1, 6))], 'c': [rng.int(0, 10**9) for _ in range(rng.int(1, 6))]}


def random_big(rng):
    return {'a': [rng.int(0, 10**9) for _ in range(2000)], 'b': [rng.int(0, 10**9) for _ in range(2000)], 'c': [rng.int(0, 10**9) for _ in range(2000)]}


def max_values(rng):
    # One array is all at the value limit; the other two are random.
    return {'a': [10**9] * 2000, 'b': [rng.int(0, 10**9) for _ in range(2000)], 'c': [rng.int(0, 10**9) for _ in range(2000)]}
