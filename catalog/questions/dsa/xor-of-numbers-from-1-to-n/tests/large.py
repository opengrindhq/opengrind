# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.

LIMIT = 1_000_000_000


def limit_minus_one(rng):
    # One below the largest allowed n.
    return {"n": LIMIT - 1}


def random_large(rng):
    # A random n near the top of the range, away from the explicit limit tests.
    return {"n": rng.int(20_000, LIMIT - 2)}
