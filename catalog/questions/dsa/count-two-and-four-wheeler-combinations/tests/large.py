# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.


def max_wheels(rng):
    return {"wheels": 1_000_000_000}


def odd_max(rng):
    return {"wheels": 999_999_999}


def random_big(rng):
    # Even totals only, between 2 and 999,999,998, so they never repeat the fixed tests above.
    return {"wheels": 2 * rng.int(1, 499_999_999)}
