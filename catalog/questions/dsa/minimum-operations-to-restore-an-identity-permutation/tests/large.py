"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""


def largest_n(rng):
    return {"n": 1000}


def long_cycle(rng):
    # The longest run of operations for any even n up to 1000 comes from n = 948.
    return {"n": 948}


def random_even(rng):
    return {"n": 2 * rng.int(400, 499)}
