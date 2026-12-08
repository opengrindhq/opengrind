"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name. Expected outputs are computed by the build, never written here."""


def random_row(rng):
    return {"nums": [rng.int(1, 10) for _ in range(10000)]}


def full_row(rng):
    # Every value at the limit: one value appears 10,000 times.
    return {"nums": [10] * 10000}


def spread_row(rng):
    # Value v appears 100 times v, so the counts 100 to 1000 are all different.
    nums = []
    for v in range(1, 11):
        nums.extend([v] * (v * 100))
    rng.shuffle(nums)
    return {"nums": nums}
