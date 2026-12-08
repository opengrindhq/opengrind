"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

PRIMES = [2, 3, 5, 7, 11, 13, 17, 19, 23, 29]


def random_row(rng):
    return {"nums": [rng.int(1, 30) for _ in range(100)]}


def all_thirty(rng):
    # Every number at the top of its range, the longest list allowed.
    return {"nums": [30] * 100}


def prime_row(rng):
    # Only primes: a common run of them multiplies into a least common multiple far past 32 bits.
    return {"nums": [PRIMES[rng.int(0, 9)] for _ in range(100)]}
