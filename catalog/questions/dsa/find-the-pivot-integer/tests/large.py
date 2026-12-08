"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""


def top_limit(rng):
    return {"n": 1000}


def odd_top(rng):
    return {"n": 997}


def random_n(rng):
    # The middle range holds no pivot at all, so every answer here is -1.
    return {"n": rng.int(500, 900)}
