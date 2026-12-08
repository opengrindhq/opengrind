"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

N = 10  # the most numbers a list may hold


def random_ten(rng):
    return {"nums": [rng.int(2, 1000) for _ in range(N)]}


def high_values(rng):
    return {"nums": [rng.int(900, 1000) for _ in range(N)]}


def extremes(rng):
    # Only the two ends of the range appear, in a random order.
    return {"nums": [2 if rng.int(0, 1) == 0 else 1000 for _ in range(N)]}
