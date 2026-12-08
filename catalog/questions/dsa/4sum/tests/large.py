"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 200


def large_random(rng):
    # Values are kept to a quarter of the limit, so the target built from four of them stays in range.
    nums = [rng.int(-250_000_000, 250_000_000) for _ in range(N)]
    return {"nums": nums, "target": nums[0] + nums[1] + nums[2] + nums[3]}


def large_small_range(rng):
    # Few distinct values among many positions: lots of repeated values and many answers.
    return {"nums": [rng.int(-10, 10) for _ in range(N)], "target": rng.int(-5, 5)}


def large_near_zero(rng):
    return {"nums": [rng.int(-1000, 1000) for _ in range(N)], "target": 0}
