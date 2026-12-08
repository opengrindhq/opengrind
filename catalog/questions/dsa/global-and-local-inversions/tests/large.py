"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def identity_max(rng):
    return {"nums": list(range(100_000))}


def ideal_max(rng):
    # Sorted, with some disjoint neighbour pairs swapped: every inversion is local.
    nums = list(range(100_000))
    for i in range(0, 99_999, 2):
        if rng.int(0, 1):
            nums[i], nums[i + 1] = nums[i + 1], nums[i]
    return {"nums": nums}


def far_swap_max(rng):
    # Sorted, except two values two places apart in the middle: one inversion is not local.
    nums = list(range(100_000))
    nums[50_000], nums[50_002] = nums[50_002], nums[50_000]
    return {"nums": nums}


def random_max(rng):
    nums = list(range(100_000))
    rng.shuffle(nums)
    return {"nums": nums}
