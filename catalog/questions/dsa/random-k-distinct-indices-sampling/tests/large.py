# Generators for the large tests. Each takes the seeded rng and returns the arguments by name.


def random_span(rng):
    # The lower bound is random; the upper bound is the largest allowed, 12.
    return {"low": rng.int(2, 10), "high": 12}
