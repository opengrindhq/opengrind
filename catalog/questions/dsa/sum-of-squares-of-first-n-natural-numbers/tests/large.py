# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.

N_MAX = 500000


def max_n(rng):
    return {"n": N_MAX}


def random_n(rng):
    return {"n": rng.int(100001, 499999)}


def odd_large(rng):
    return {"n": 2 * rng.int(100000, 249999) + 1}
