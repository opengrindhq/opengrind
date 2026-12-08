# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.

def big_odd(rng):
    return {'n': 199}


def big_doubly(rng):
    return {'n': 200}


def big_singly(rng):
    return {'n': 198}


def random_size(rng):
    return {'n': rng.int(101, 197)}
