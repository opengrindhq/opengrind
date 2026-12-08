"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 1000


def long_random(rng):
    # Values spread over the whole range, so most steps change direction often.
    return {"nums": [rng.int(0, 1000) for _ in range(N)]}


def long_rising(rng):
    # Strictly increasing: N different values picked from 0 to 1000, in order. The answer is 2.
    return {"nums": sorted(rng.sample(list(range(0, 1001)), N))}


def long_small_values(rng):
    # Only the values 0, 1 and 2, so equal neighbours are everywhere.
    return {"nums": [rng.int(0, 2) for _ in range(N)]}
