# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.

def max_random(rng):
    e = rng.int(2, 99)
    return {'d': 2000, 'e': e, 'f': rng.int(0, e - 1)}

def max_mod_one(rng):
    return {'d': 2000, 'e': 1, 'f': 0}

def max_edge(rng):
    # The largest modulus and the largest remainder.
    return {'d': 2000, 'e': 100, 'f': 99}
