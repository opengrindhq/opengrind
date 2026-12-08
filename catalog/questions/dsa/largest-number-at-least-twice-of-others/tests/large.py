"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 50


def peak_over_small(rng):
    # The largest is 100 and every other number is at most 50, so the answer is its position.
    values = [rng.int(0, 50) for _ in range(N - 1)]
    values.insert(rng.int(0, N - 1), 100)
    return {"nums": values}


def peak_among_many(rng):
    # The largest is 100 and the rest are random below 100, so the answer is usually -1.
    values = [rng.int(0, 99) for _ in range(N - 1)]
    values.insert(rng.int(0, N - 1), 100)
    return {"nums": values}


def peak_among_zeros(rng):
    values = [0] * (N - 1)
    values.insert(rng.int(0, N - 1), 100)
    return {"nums": values}
