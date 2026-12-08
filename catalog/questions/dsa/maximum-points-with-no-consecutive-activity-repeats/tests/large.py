# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.
N = 100000


def random_points(rng):
    return {"points": [[rng.int(1, 100), rng.int(1, 100), rng.int(1, 100)] for _ in range(N)]}


def full_points(rng):
    # Every value at the limit: the largest possible total.
    return {"points": [[100, 100, 100] for _ in range(N)]}


def cycling_points(rng):
    # Values repeat in a fixed cycle, so equal totals show up on many days.
    return {"points": [[(i * 7) % 100 + 1, (i * 13) % 100 + 1, (i * 29) % 100 + 1] for i in range(N)]}
