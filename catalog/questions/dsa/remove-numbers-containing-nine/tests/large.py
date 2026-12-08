"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""


def random_n(rng):
    # Drawn from the top tenth of the limit, kept clear of the fixed tests and of top_n's range.
    return {"n": rng.int(90001, 99980)}


def top_n(rng):
    # Near the top of the limit, just below the fixed 99,999 test.
    return {"n": rng.int(99990, 99998)}
