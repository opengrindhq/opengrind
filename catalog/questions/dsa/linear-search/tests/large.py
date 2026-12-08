"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_row(rng):
    nums = [rng.int(-1_000_000_000, 1_000_000_000) for _ in range(N)]
    target = nums[rng.int(0, N - 1)]
    return {"nums": nums, "target": target}


def absent_row(rng):
    # Values are all non-negative, so the target below the 32-bit range is never present.
    nums = [rng.int(0, 10_000) for _ in range(N)]
    return {"nums": nums, "target": -2_147_483_648}


def late_row(rng):
    # Only the last position holds the target, so the scan must go to the end.
    nums = [rng.int(1, 1_000) for _ in range(N - 1)]
    nums.append(2_147_483_647)
    return {"nums": nums, "target": 2_147_483_647}
