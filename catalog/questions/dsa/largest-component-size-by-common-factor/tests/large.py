"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 20_000
LIMIT = 100_000


def big_random(rng):
    # Distinct values anywhere in the range: a mix of primes, composites and isolated numbers.
    return {"nums": rng.sample(range(1, LIMIT + 1), N)}


def big_even(rng):
    # Only even values, so every number is linked through the prime 2.
    return {"nums": rng.sample(range(2, LIMIT + 1, 2), N)}


def big_coprime(rng):
    # Values with no factor 2, 3 or 5: most share no factor with each other, so the groups stay small.
    pool = [x for x in range(1, LIMIT + 1) if x % 2 and x % 3 and x % 5]
    return {"nums": rng.sample(pool, N)}
