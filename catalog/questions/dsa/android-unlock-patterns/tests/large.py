"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
The inputs are the largest the statement allows: every length from one dot to nine."""


def all_lengths(rng):
    return {"m": 1, "n": 9}


def top_length(rng):
    return {"m": 9, "n": 9}


def middle_range(rng):
    return {"m": 4, "n": 7}
