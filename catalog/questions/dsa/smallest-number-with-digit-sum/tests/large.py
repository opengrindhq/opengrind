"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""


def large_random(rng):
    n = rng.int(2000, 5000)
    return {"n": n, "k": rng.int(1, 9 * n)}


def large_all_nines(rng):
    # The largest sum a 5000-digit number can have: every digit 9.
    return {"n": 5000, "k": 45000}


def large_leading_one(rng):
    # The smallest sum: a 1 followed by zeros.
    return {"n": 5000, "k": 1}


def large_no_answer(rng):
    # Far above 9 times n, so there is no answer.
    return {"n": 5000, "k": 1000000}
