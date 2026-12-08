# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.

def max_terms(rng):
    return {"x": 100000}


def near_max(rng):
    return {"x": 99999}


def random_terms(rng):
    return {"x": rng.int(60000, 99998)}
