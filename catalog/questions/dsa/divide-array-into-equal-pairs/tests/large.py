"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

HALF = 500


def random_true(rng):
    # Every value appears twice, then the list is shuffled: a valid split always exists.
    values = [rng.int(1, 500) for _ in range(HALF)]
    nums = values + values
    rng.shuffle(nums)
    return {"nums": nums}


def random_near(rng):
    # The same shape, with one copy changed to a different value, so the split usually breaks.
    values = [rng.int(1, 500) for _ in range(HALF)]
    nums = values + values
    rng.shuffle(nums)
    nums[0] = 500 if nums[0] != 500 else 1
    return {"nums": nums}


def all_same(rng):
    return {"nums": [250] * (2 * HALF)}
