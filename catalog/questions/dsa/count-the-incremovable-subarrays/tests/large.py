"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def long_increasing(rng):
    # Strictly increasing up to the value limit: every subarray can be removed, so the count is N * (N + 1) / 2.
    return {"nums": [1_000_000_000 - N + 1 + i for i in range(N)]}


def long_random(rng):
    return {"nums": [rng.int(1, 1_000_000_000) for _ in range(N)]}


def long_one_dip(rng):
    # Increasing by two at each step, with one value dropped to 1 in the middle.
    nums = [2 * i + 2 for i in range(N)]
    nums[N // 2] = 1
    return {"nums": nums}
