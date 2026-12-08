"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name."""

N = 100_000


def random_row(rng):
    return {"obstacles": [rng.int(1, 10_000) for _ in range(N)]}


def full_row(rng):
    # Every obstacle at the limit: a jump of 3 still gets past them all.
    return {"obstacles": [10_000] * N}


def dense_row(rng):
    # Every value from 2 to 10,000 is an obstacle, so each jump length up to 10,000 is blocked and the answer is 10,001.
    return {"obstacles": [i for i in range(2, 10_001)]}
