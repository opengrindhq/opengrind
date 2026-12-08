"""Generators for the random tests. Each takes the harness's seeded `rng` and returns the arguments by name."""


def random_case(rng):
    return {"fn": rng.int(1, 9), "z": rng.int(1, 100)}


def max_target(rng):
    # The target at its limit, with one of six formulas the small tests don't use at 100.
    return {"fn": [1, 3, 4, 6, 7, 8][rng.int(0, 5)], "z": 100}
