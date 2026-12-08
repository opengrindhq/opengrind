"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""

N = 100_000


def random_values(rng):
    return {"nums": [rng.int(1, 1000) for _ in range(N)]}


def full_range(rng):
    # Every value from 1 to 1000, repeated, in a shuffled order.
    base = list(range(1, 1001)) * 100
    rng.shuffle(base)
    return {"nums": base}


def flat_row(rng):
    # One value repeated at the top of the range: no triple at all.
    return {"nums": [1000] * N}
