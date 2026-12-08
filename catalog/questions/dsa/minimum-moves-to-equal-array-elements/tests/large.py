"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def wide_low(rng):
    # One element sits at the lowest limit; the rest sit in a band 21,000 wide, so the answer stays
    # below 2^31 as the statement guarantees.
    return {"nums": [-1000000000] + [-1000000000 + rng.int(0, 21000) for _ in range(99999)]}


def wide_high(rng):
    # The same band, at the top of the range.
    return {"nums": [1000000000] + [1000000000 - rng.int(0, 21000) for _ in range(99999)]}


def near_equal(rng):
    # Every element is 999,999,999 except one, which is 19,999 lower.
    nums = [999999999] * 100000
    nums[rng.int(0, 99999)] = 999980000
    return {"nums": nums}
