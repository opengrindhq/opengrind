"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""


def random_pair(rng):
    return {"x": rng.int(-100_000_000, 100_000_000), "y": rng.int(1, 100_000_000), "n": rng.int(9_000, 10_000)}


def long_repeat(rng):
    # A repeating expansion that runs to the last digit at the largest allowed size.
    return {"x": -100_000_000, "y": 99_999_989, "n": 10_000}


def whole_only(rng):
    # Exact division: every digit after the point is zero.
    return {"x": 100_000_000, "y": 1, "n": 10_000}
