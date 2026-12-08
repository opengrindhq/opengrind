# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.

def max_size(rng):
    # The largest allowed n: the most pairs, and the slowest case for any pair-by-pair method.
    return {'n': 5000}

def near_max(rng):
    return {'n': 4999}

def random_size(rng):
    return {'n': rng.int(2000, 4998)}
