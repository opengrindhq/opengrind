"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name."""

# The whole input space is 100 by 10, so the large tests sit at its corners and in the middle.


def top_limit(rng):
    return {"n": 100, "t": 10}


def low_limit(rng):
    return {"n": 1, "t": 10}


def random_pair(rng):
    return {"n": rng.int(1, 100), "t": rng.int(1, 10)}
