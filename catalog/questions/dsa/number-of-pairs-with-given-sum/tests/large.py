"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def all_zero(rng):
    return {"nums": [0] * N, "target": 0}


def few_distinct(rng):
    return {"nums": [rng.int(-50, 50) for _ in range(N)], "target": rng.int(-100, 100)}


def full_range(rng):
    nums = [rng.int(-10_000, 10_000) for _ in range(N)]
    i = rng.int(0, N - 1)
    j = (i + rng.int(1, N - 1)) % N
    target = nums[i] + nums[j]
    # Keep the target inside its limits; if the pair's sum is outside, use a pair that is not.
    if not -10_000 <= target <= 10_000:
        nums[i], nums[j] = 10_000, 0
        target = 10_000
    return {"nums": nums, "target": target}
