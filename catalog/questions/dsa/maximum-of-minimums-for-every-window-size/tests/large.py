"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""

N = 10_000


def random_row(rng):
    return {"arr": [rng.int(-1_000_000_000, 1_000_000_000) for _ in range(N)]}


def rising_row(rng):
    # Strictly increasing from -10^9 up to just under 10^9.
    return {"arr": [i * 200_000 - 1_000_000_000 for i in range(N)]}


def value_edges(rng):
    # Every value is at one of the two limits, in a random order.
    return {"arr": [1_000_000_000 if rng.int(0, 1) == 0 else -1_000_000_000 for _ in range(N)]}


def full_equal(rng):
    # Every value at the upper limit: all windows tie.
    return {"arr": [1_000_000_000] * N}
