"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""


def max_multiple_of_three(rng):
    # A large multiple of three, so the all-equal split exists.
    return {"n": 999_999}


def max_plain(rng):
    # The largest allowed N, which is not a multiple of three.
    return {"n": 1_000_000}


def mid_random(rng):
    return {"n": rng.int(500_000, 600_000)}
