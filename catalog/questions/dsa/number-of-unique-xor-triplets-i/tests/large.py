# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.


def shuffled_1000(rng):
    nums = list(range(1, 1001))
    rng.shuffle(nums)
    return {"nums": nums}


def shuffled_1023(rng):
    nums = list(range(1, 1024))
    rng.shuffle(nums)
    return {"nums": nums}


def shuffled_1024(rng):
    nums = list(range(1, 1025))
    rng.shuffle(nums)
    return {"nums": nums}


def shuffled_32768(rng):
    nums = list(range(1, 32769))
    rng.shuffle(nums)
    return {"nums": nums}


def shuffled_max(rng):
    # The largest allowed length.
    nums = list(range(1, 100001))
    rng.shuffle(nums)
    return {"nums": nums}


def shuffled_max_odd(rng):
    # One below the largest length.
    nums = list(range(1, 100000))
    rng.shuffle(nums)
    return {"nums": nums}
