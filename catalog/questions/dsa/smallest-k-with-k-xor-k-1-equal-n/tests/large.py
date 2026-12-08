"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name."""


def random_n(rng):
    return {"n": rng.int(1, 1_000_000_000)}


def mersenne_top(rng):
    # 2^29 - 1, the largest value of this form within the limit.
    return {"n": (1 << 29) - 1}


def near_limit(rng):
    return {"n": 1_000_000_000 - rng.int(0, 1000)}
