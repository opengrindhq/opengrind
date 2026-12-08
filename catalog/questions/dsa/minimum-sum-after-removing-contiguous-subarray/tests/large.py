"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""

N = 100_000


def random_big(rng):
    # A fixed long block, so the brute force really sums about 60,000 blocks of 40,000 values each.
    return {"values": [rng.int(-10_000, 10_000) for _ in range(N)], "m": 40_000}


def rising_big(rng):
    # Values rise steadily from -10,000 to 9,999, so the best block is near the end.
    return {"values": [i // 5 - 10_000 for i in range(N)], "m": 50_000}


def full_big(rng):
    # Every value at the limit, with a single removed value.
    return {"values": [10_000] * N, "m": 1}
