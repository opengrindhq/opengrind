"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 1000


def random_wide(rng):
    # Values at the limits in both directions. A target of 2 * 10^9 allows every jump, so the answer is N - 1.
    return {"nums": [rng.int(-10**9, 10**9) for _ in range(N)], "target": 2 * 10**9}


def shuffled_ladder(rng):
    # Each value differs from its neighbour in the ladder by one, so most jumps are blocked by a gap.
    nums = list(range(N))
    rng.shuffle(nums)
    return {"nums": nums, "target": 1}


def small_values(rng):
    return {"nums": [rng.int(-1000, 1000) for _ in range(N)], "target": 50}
