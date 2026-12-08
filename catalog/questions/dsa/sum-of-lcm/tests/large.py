"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""


def prime_max(rng):
    # 9973 is the largest prime below 10000, so the divisors of n are few and no shortcut helps.
    return {"n": 9973}


def smooth_max(rng):
    # 7560 has 64 divisors, the case where the divisor scan does the most work.
    return {"n": 7560}


def random_large(rng):
    n = rng.int(2000, 9999)
    while n in (9973, 7560, 2003):
        n = rng.int(2000, 9999)
    return {"n": n}
