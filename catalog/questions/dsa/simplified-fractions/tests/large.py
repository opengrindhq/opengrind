"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name."""


def at_limit(rng):
    # The largest allowed denominator: the longest answer.
    return {"n": 100}


def just_under(rng):
    # One below the limit, so the answer is close to the largest but not the same input.
    return {"n": 99}
