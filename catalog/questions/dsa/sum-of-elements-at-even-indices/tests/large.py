"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""

N = 100_000


def random_row(rng):
    return {"nums": [rng.int(-10_000, 10_000) for _ in range(N)]}


def lowest_row(rng):
    # Every value at the lower limit: the most negative possible answer.
    return {"nums": [-10_000] * N}


def alternating_row(rng):
    # Even indices hold the lowest value, odd indices the highest, so summing the odd positions would give the wrong answer.
    return {"nums": [-10_000 if i % 2 == 0 else 10_000 for i in range(N)]}
