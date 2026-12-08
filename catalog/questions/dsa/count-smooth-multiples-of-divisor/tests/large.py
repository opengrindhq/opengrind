# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.


def large_random(rng):
    return {"n": rng.int(900_000_000, 1_000_000_000), "d": rng.int(1, 1_000_000)}


def large_tiny_divisor(rng):
    # A fixed n just below the limit, with a small divisor so many numbers qualify.
    return {"n": 999_999_999, "d": rng.int(1, 60)}


def large_leftover(rng):
    # d has the factor 7, so no number built from 2, 3 and 5 can be a multiple of it.
    return {"n": rng.int(999_000_000, 999_999_999), "d": 7 * rng.int(1, 100_000)}
