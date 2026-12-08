"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Values stay within 1 to the length of the list, as the constraints require."""


def random_200(rng):
    return {"nums": [rng.int(1, 200) for _ in range(200)]}


def skewed_200(rng):
    # 120 copies of one value, the rest spread out: the rows pile up on one value.
    nums = [7] * 120 + [rng.int(1, 200) for _ in range(80)]
    rng.shuffle(nums)
    return {"nums": nums}


def all_same_200(rng):
    return {"nums": [200] * 200}
