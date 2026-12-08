"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def max_numbers(rng):
    # The largest row: too long to write out, so it has to be worked out from the passes.
    return {"n": 1_000_000_000}


def odd_max_numbers(rng):
    # One less than the limit, so the first pass from the right sees an odd count.
    return {"n": 999_999_999}


def random_big_numbers(rng):
    # A large row whose size is picked at random.
    return {"n": rng.int(100_000_000, 1_000_000_000)}
