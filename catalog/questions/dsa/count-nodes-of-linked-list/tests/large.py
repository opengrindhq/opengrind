"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name. Expected outputs are computed by the build."""

N = 100000


def random_big(rng):
    return {"head": [rng.int(-1000000000, 1000000000) for _ in range(N)]}


def extremes_big(rng):
    # Every value sits at one of the two limits, chosen at random.
    return {"head": [1000000000 if rng.int(0, 1) else -1000000000 for _ in range(N)]}


def full_big(rng):
    # Every node holds the lowest allowed value.
    return {"head": [-1000000000] * N}
