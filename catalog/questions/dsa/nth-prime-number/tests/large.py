# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.
# Expected answers are computed by the build, never written here.


def top_prime(rng):
    # The largest allowed n.
    return {"n": 10000}


def high_prime(rng):
    return {"n": rng.int(9001, 9999)}


def mid_prime(rng):
    return {"n": rng.int(4001, 8000)}
