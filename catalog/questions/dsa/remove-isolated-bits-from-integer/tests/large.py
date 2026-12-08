"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name."""


def random_full(rng):
    return {"n": rng.int(0, 999_999_999)}


def random_high(rng):
    return {"n": rng.int(999_999_000, 999_999_999)}


def sparse_pattern(rng):
    # Set bits at every odd position up to 29: almost every 1 is isolated.
    return {"n": 0x2AAAAAAA}
