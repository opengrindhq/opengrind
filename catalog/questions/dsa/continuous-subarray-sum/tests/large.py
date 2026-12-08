"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def max_random(rng):
    # Values up to 20,000 keep the total under 2 × 10^9, inside the sum limit.
    return {"nums": [rng.int(0, 20_000) for _ in range(N)], "k": 9_973}


def max_random_big_k(rng):
    # Sums of short runs stay far below k, so only a run of zeros can qualify.
    return {"nums": [rng.int(0, 20_000) for _ in range(N)], "k": 2_000_000_000}


def max_all_high(rng):
    # Every value is 20,000: the whole array sums to 2 × 10^9, the only multiple of k in range.
    return {"nums": [20_000] * N, "k": 2_000_000_000}
