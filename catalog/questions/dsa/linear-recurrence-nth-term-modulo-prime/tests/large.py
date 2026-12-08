# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.

def max_n(rng):
    return {"n": 1000000000}


def random_big(rng):
    return {"n": rng.int(500000000, 999999999)}


def random_mid(rng):
    return {"n": rng.int(100000, 9999999)}
