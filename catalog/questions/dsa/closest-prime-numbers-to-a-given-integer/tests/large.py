# Generators for the large tests. Each takes the harness rng and returns the arguments by name.


def random_top(rng):
    # Values near the upper limit, where the nearest prime is still close.
    return {'n': rng.int(900_000, 1_000_000)}


def random_wide(rng):
    # Any value in the full allowed range.
    return {'n': rng.int(2, 1_000_000)}
