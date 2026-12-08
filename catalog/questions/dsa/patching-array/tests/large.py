"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

LIMIT_N = 2_147_483_647


def random_thousand(rng):
    return {"nums": sorted(rng.int(1, 10_000) for _ in range(1000)), "n": LIMIT_N}


def consecutive_thousand(rng):
    # Every value from 1 to 1000 is already present, so only the large part of the range needs patches.
    return {"nums": list(range(1, 1001)), "n": LIMIT_N}


def dense_small(rng):
    # Small values only, so most of the list is useful and the limit is a billion.
    return {"nums": sorted(rng.int(1, 10) for _ in range(1000)), "n": 1_000_000_000}
