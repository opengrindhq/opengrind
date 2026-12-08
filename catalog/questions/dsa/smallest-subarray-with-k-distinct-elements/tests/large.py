"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""

N = 200000


def random_row(rng):
    return {"values": [rng.int(-100000, 100000) for _ in range(N)], "k": 40}


def few_values_row(rng):
    # Only 300 distinct values exist, so k = 299 is reachable but needs a long part.
    return {"values": [rng.int(1, 300) for _ in range(N)], "k": 299}


def no_answer_row(rng):
    # Only 1000 distinct values exist, so k = 1001 can never be met.
    return {"values": [rng.int(1, 1000) for _ in range(N)], "k": 1001}
