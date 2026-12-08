def gen_large_all_odd(rng):
    return {"nums": [rng.int(0, 49999) * 2 + 1 for _ in range(2000)]}


def gen_large_random(rng):
    return {"nums": [rng.int(0, 100000) for _ in range(2000)]}


def gen_large_frequent_zero(rng):
    nums = [0] * 1000 + [rng.int(1, 100000) for _ in range(1000)]
    rng.shuffle(nums)
    return {"nums": nums}
