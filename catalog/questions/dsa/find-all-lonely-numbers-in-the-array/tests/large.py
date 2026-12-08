"""Generators for the large tests: 100,000 values at the limits, drawn from the harness's seeded rng."""

N = 100_000


def spread_out(rng):
    # Values ten apart, so no value touches another: every one is lonely.
    values = [i * 10 for i in range(N)]
    rng.shuffle(values)
    return {"nums": values}


def random_large(rng):
    # Any value up to the top of the range, so most values appear once.
    return {"nums": [rng.int(0, 1_000_000) for _ in range(N)]}


def dense_large(rng):
    # Only 1,000 possible values, so almost every value repeats and none is lonely.
    return {"nums": [rng.int(0, 999) for _ in range(N)]}
