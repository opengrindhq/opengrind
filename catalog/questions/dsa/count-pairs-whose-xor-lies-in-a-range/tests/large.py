"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 20_000


def random_values(rng):
    # Random values in the full range, with a random range of XOR values to count.
    nums = [rng.int(1, 20_000) for _ in range(N)]
    low = rng.int(1, 20_000)
    high = rng.int(low, 20_000)
    return {"nums": nums, "low": low, "high": high}


def distinct_values(rng):
    # Every value from 1 to 20,000 appears once, over the full range.
    nums = rng.sample(range(1, 20_001), N)
    return {"nums": nums, "low": 1, "high": 20_000}


def repeated_values(rng):
    # Values only from 1 to 40, so equal pairs are common.
    nums = [rng.int(1, 40) for _ in range(N)]
    return {"nums": nums, "low": 3, "high": 40}
