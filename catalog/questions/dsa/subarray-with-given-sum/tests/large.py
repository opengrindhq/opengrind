"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def value_full(rng):
    return {"nums": [1_000_000_000] * N, "target": 100_000_000_000_000}


def negative_full(rng):
    return {"nums": [-1_000_000_000] * N, "target": -100_000_000_000_000}


def random_hit(rng):
    nums = [rng.int(-1_000_000_000, 1_000_000_000) for _ in range(N)]
    lo = rng.int(0, N - 1)
    hi = rng.int(lo, N - 1)
    return {"nums": nums, "target": sum(nums[lo:hi + 1])}


def random_positive(rng):
    return {"nums": [rng.int(1, 1_000_000_000) for _ in range(N)], "target": 0}
