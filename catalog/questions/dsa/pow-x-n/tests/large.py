"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

INT_MIN = -2_147_483_648
INT_MAX = 2_147_483_647


def random_row(rng):
    # Pick an exponent of either sign and a base of 2 to a small power over it, so the answer is 2 to a power
    # between -3 and 3, and the base stays within its limits.
    n = rng.int(2, INT_MAX) * (1 if rng.int(0, 1) == 0 else -1)
    t = rng.int(-3, 3)
    return {"x": 2.0 ** (t / n), "n": n}


def tiny_answers(rng):
    # Negative exponents at the limit with a base just above 1: the answer is almost zero.
    n = INT_MIN + rng.int(0, 1000)
    return {"x": 1.0 + rng.int(1, 9) * 1e-7, "n": n}
