"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

PAIRS = 14_999  # 2 * 14,999 + 1 = 29,999 values, just under the limit


def _with_one_single(rng):
    # Distinct values: one single, and PAIRS values that each appear twice.
    picked = rng.sample(list(range(-30_000, 30_001)), PAIRS + 1)
    nums = []
    for value in picked[1:]:
        nums.append(value)
        nums.append(value)
    nums.append(picked[0])
    return nums


def random_pairs(rng):
    nums = _with_one_single(rng)
    rng.shuffle(nums)
    return {"nums": nums}


def sorted_pairs(rng):
    # The same kind of list, in ascending order: equal values sit side by side.
    nums = _with_one_single(rng)
    return {"nums": sorted(nums)}
