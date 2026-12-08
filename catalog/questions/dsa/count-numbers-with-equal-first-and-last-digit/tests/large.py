# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.


def full_range(rng):
    return {'low': 1, 'high': 10**15}


def random_wide(rng):
    low = rng.int(1, 10**15)
    high = rng.int(low, 10**15)
    return {'low': low, 'high': high}


def near_top(rng):
    low = rng.int(10**14, 10**15 - 1)
    return {'low': low, 'high': 10**15}
