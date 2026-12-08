"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 5000


def all_thousand(rng):
    # Every value is at the limit, so every pair has the same divisor and the list is as long as allowed.
    return {"head": [1000] * N}


def random_values(rng):
    # Values from 1 to 1000 at random.
    return {"head": [rng.int(1, 1000) for _ in range(N)]}


def multiples_of_sixty(rng):
    # Every value is a multiple of 60, so the divisors are large and many pairs repeat a value.
    return {"head": [60 * rng.int(1, 16) for _ in range(N)]}
