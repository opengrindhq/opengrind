"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name."""

N = 100_000


def random_list(rng):
    return {"head": [rng.int(0, 100_000) for _ in range(N)]}


def ramp_list(rng):
    # Values climb from 0 to 99,999. A recursive reversal would go as deep as the list is long.
    return {"head": list(range(N))}


def falling_list(rng):
    return {"head": [N - 1 - i for i in range(N)]}
