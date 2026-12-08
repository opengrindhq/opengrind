# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.


def max_random(rng):
    # Near the top of the range, so the answer is long and no shortcut applies.
    return {"n": rng.int(9001, 9900)}


def max_prime(rng):
    # 9973 is the largest prime below 10,000.
    return {"n": 9973}


def max_nines(rng):
    # 9999 = 9 × 11 × 101, so the answer must be built carefully.
    return {"n": 9999}
