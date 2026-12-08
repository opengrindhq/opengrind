"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.
Expected outputs are computed by the build, never written here."""


def big_trailing_zero(rng):
    # Near the top of the range, always ending in a zero.
    return {"num": rng.int(10000, 99999) * 10}


def big_no_zero(rng):
    # Near the top of the range, with a last digit that is not zero.
    num = rng.int(100000, 999989)
    if num % 10 == 0:
        num += 1
    return {"num": num}


def random_number(rng):
    return {"num": rng.int(0, 1000000)}
