"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
The expected outputs are computed by the build, never written here."""


def random_sticks(rng):
    return {"sticks": [rng.int(1, 10000) for _ in range(10000)]}


def increasing_sticks(rng):
    return {"sticks": list(range(1, 10001))}


def decreasing_sticks(rng):
    return {"sticks": list(range(10000, 0, -1))}


def equal_sticks(rng):
    return {"sticks": [10000] * 10000}
