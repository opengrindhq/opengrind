"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_counts(rng):
    return {
        "divisor1": rng.int(2, 100000),
        "divisor2": rng.int(2, 100000),
        "unique_cnt1": rng.int(1, 499999999),
        "unique_cnt2": rng.int(1, 499999999),
    }


def limit_counts(rng):
    # Both divisors at the limit and the two counts as large as the sum allows.
    return {"divisor1": 100000, "divisor2": 100000, "unique_cnt1": 499999999, "unique_cnt2": 500000000}


def large_primes(rng):
    # Two prime divisors, so almost no number is a multiple of both.
    return {
        "divisor1": 99991,
        "divisor2": 99989,
        "unique_cnt1": rng.int(1, 10**8),
        "unique_cnt2": rng.int(1, 10**8),
    }
