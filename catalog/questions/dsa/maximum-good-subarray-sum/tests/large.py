"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def large_random(rng):
    # Small values and a small gap, so many runs are good.
    return {"nums": [rng.int(-1000, 1000) for _ in range(N)], "k": 7}


def large_binary(rng):
    # Only two values, a billion apart: the best run is long, so its total passes 32 bits.
    return {"nums": [1_000_000_000 if rng.int(0, 1) else 0 for _ in range(N)], "k": 1_000_000_000}


def large_skewed(rng):
    # Almost every value is 7, with a few 1s to pair with them.
    nums = [7] * (N - 10) + [1] * 10
    rng.shuffle(nums)
    return {"nums": nums, "k": 6}
