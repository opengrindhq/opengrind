# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.

N = 100_000


def random_list(rng):
    return {"nums": [rng.int(-10_000, 10_000) for _ in range(N)]}


def skewed_list(rng):
    # Only 25 distinct values, so counts are large and close together.
    pool = [rng.int(-10_000, 10_000) for _ in range(25)]
    return {"nums": [pool[rng.int(0, 24)] for _ in range(N)]}


def extremes_list(rng):
    # Values sit at the limits and at zero.
    picks = [-10_000, 10_000, 0]
    return {"nums": [picks[rng.int(0, 2)] for _ in range(N)]}
