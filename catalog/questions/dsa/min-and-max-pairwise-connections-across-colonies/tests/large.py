# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.
# Expected outputs are computed by the build, never written here.


def random_split(rng):
    m = rng.int(50000, 100000)
    n = rng.int(1, m)
    return {'m': m, 'n': n}


def few_colonies(rng):
    return {'m': 100000, 'n': rng.int(2, 9)}


def many_colonies(rng):
    return {'m': 100000, 'n': rng.int(90000, 100000)}
