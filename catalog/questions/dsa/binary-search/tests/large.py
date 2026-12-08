"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 10_000


def _sorted_values(rng):
    # Distinct values across the whole allowed range, in ascending order.
    return sorted(rng.sample(list(range(-9_999, 10_000)), N))


def random_sorted(rng):
    nums = _sorted_values(rng)
    return {"nums": nums, "target": nums[rng.int(0, N - 1)]}


def random_absent(rng):
    nums = _sorted_values(rng)
    taken = set(nums)
    target = rng.int(-9_999, 9_999)
    while target in taken:
        target = rng.int(-9_999, 9_999)
    return {"nums": nums, "target": target}


def last_value(rng):
    # The target is the largest value, so the answer is the very last position.
    nums = _sorted_values(rng)
    return {"nums": nums, "target": nums[-1]}
