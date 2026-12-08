"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""

N = 100_000


def max_random(rng):
    return {"nums": [rng.int(-10**9, 10**9) for _ in range(N)]}


def max_distinct(rng):
    values = [i * 7 - 350_000 for i in range(N)]
    rng.shuffle(values)
    return {"nums": values}


def max_all_equal(rng):
    return {"nums": [10**9] * N}
