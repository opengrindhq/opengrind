"""Generators for the small random and large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and
returns the arguments by name. Expected outputs are computed by the build, never written here."""

LARGE = 100_000


def small_case(rng):
    n = rng.int(2, 8)
    nums = [rng.int(0, 20) for _ in range(n)]
    return {"nums": nums, "index_difference": rng.int(0, 4), "value_difference": rng.int(0, 10)}


def last_pair_only(rng):
    # Every value is 5 except the last two. Only the final pair differs enough, so a scan that tries pairs in order
    # has to reach the very end.
    nums = [5] * LARGE
    nums[-2] = 0
    nums[-1] = 10**9
    return {"nums": nums, "index_difference": 1, "value_difference": 10**9}


def all_equal_large(rng):
    # Every value is the same, so no pair differs at all: the answer is [-1, -1] after a full scan.
    return {"nums": [7] * LARGE, "index_difference": 1, "value_difference": 1}


def random_large(rng):
    nums = [rng.int(0, 10**9) for _ in range(LARGE)]
    return {"nums": nums, "index_difference": rng.int(1, LARGE), "value_difference": rng.int(0, 10**9)}
