# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.


def random_number(rng):
    return {"n": rng.int(1, 999_999_999)}


def random_top(rng):
    # Always nine digits, so the mapping runs over a long number.
    return {"n": rng.int(100_000_000, 999_999_999)}


def max_minus_one(rng):
    # Eight 9s then an 8: every 9 becomes 0 and the 8 becomes 1, so the answer is 1.
    return {"n": 999_999_998}
