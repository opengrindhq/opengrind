"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name."""

N = 30000


def all_ones(rng):
    # Every product stays at 1, so every subarray qualifies: the largest possible answer.
    return {"nums": [1] * N, "k": 1000000}


def random_values(rng):
    return {"nums": [rng.int(1, 1000) for _ in range(N)], "k": 1000000}


def zero_limit(rng):
    return {"nums": [rng.int(1, 1000) for _ in range(N)], "k": 0}
