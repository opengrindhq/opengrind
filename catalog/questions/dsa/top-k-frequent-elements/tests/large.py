"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here.

Every value gets a different count, so the most frequent values are unique, as the statement promises."""


def _distinct_counts(rng, k):
    values = rng.sample(list(range(-10_000, 10_001)), 446)
    nums = []
    for index, value in enumerate(values):
        nums += [value] * (index + 1)
    rng.shuffle(nums)
    return {"nums": nums, "k": k}


def distinct_counts(rng):
    return _distinct_counts(rng, rng.int(1, 446))


def top_one(rng):
    return _distinct_counts(rng, 1)


def all_equal(rng):
    return {"nums": [10_000] * 100_000, "k": 1}
