"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def all_ones(rng):
    # The longest allowed input, with a carry that runs through every digit.
    return {"s": "1" * 500}


def long_random(rng):
    # 500 digits: a leading 1, then random bits.
    digits = ["1"] + [str(rng.int(0, 1)) for _ in range(499)]
    return {"s": "".join(digits)}
