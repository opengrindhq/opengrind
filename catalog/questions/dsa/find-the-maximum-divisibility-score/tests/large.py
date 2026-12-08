"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def mixed_pool(rng):
    # Small divisors and large numbers: the small divisors tend to score highest.
    nums = [rng.int(1, 1_000_000_000) for _ in range(1000)]
    divisors = [rng.int(2, 1_000) for _ in range(1000)]
    return {"nums": nums, "divisors": divisors}


def round_values(rng):
    # Every value is a multiple of a million or a thousand, at or near the upper limit.
    nums = [rng.int(1, 1_000) * 1_000_000 for _ in range(1000)]
    divisors = [rng.int(1, 1_000) * 1_000 for _ in range(1000)]
    return {"nums": nums, "divisors": divisors}
