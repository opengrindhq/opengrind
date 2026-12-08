# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.


def max_n(rng):
    return {'n': 500}


def random_n(rng):
    return {'n': rng.int(400, 499)}
