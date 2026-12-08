# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.

N_MAX = 100000


def max_size(rng):
    return {"n": N_MAX}


def random_big(rng):
    return {"n": rng.int(50000, 99999)}
