# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.
# Expected answers are computed by the build, never written here.


def random_row(rng):
    return {'arr': [rng.int(0, 100) for _ in range(100)]}


def full_row(rng):
    # Every value at the limit: 100 elements of 100 split evenly, so the gap is 0.
    return {'arr': [100] * 100}


def skewed_row(rng):
    # One large value and 99 small ones. The small values can balance the large one, so the gap is only 0 or 1.
    return {'arr': [100] + [rng.int(0, 3) for _ in range(99)]}
