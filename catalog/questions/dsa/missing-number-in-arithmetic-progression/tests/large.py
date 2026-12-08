# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.
# The expected answers are computed by the build, never written here.


def random_gap(rng):
    n = 10000
    step = rng.int(1, 200000)
    first = rng.int(-1000000000, 1000000000 - step * n)
    missing = rng.int(1, n - 1)
    return {'arr': [first + step * p for p in range(n + 1) if p != missing]}


def missing_first(rng):
    # The gap sits right after the first value.
    n = 10000
    step = rng.int(1, 200000)
    first = rng.int(-1000000000, 1000000000 - step * n)
    return {'arr': [first + step * p for p in range(n + 1) if p != 1]}


def missing_last(rng):
    # The gap sits right before the last value.
    n = 10000
    step = rng.int(1, 200000)
    first = rng.int(-1000000000, 1000000000 - step * n)
    return {'arr': [first + step * p for p in range(n + 1) if p != n - 1]}
