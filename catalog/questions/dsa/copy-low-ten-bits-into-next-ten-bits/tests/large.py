def random_value(rng):
    return {"n": rng.int(0, 2147483647)}


def max_value(rng):
    # The largest allowed input: every bit from 0 to 30 is set.
    return {"n": 2147483647}
