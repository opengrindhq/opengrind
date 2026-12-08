# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.
# Expected outputs are computed by the build, never written here.


def max_n(rng):
    # The largest allowed n.
    return {"n": 5000}


def almost_max(rng):
    # One below the largest allowed n.
    return {"n": 4999}


def random_big(rng):
    # A random n in the upper range, kept clear of the fixed hidden inputs.
    return {"n": rng.int(3001, 4998)}
