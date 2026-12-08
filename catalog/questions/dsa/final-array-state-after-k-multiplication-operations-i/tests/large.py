def gen_large_all_equal(rng):
    return {"nums": [42] * 100, "k": 10, "multiplier": 3}


def gen_large_random(rng):
    nums = [rng.int(1, 100) for _ in range(100)]
    k = rng.int(1, 10)
    mult = rng.int(1, 5)
    return {"nums": nums, "k": k, "multiplier": mult}


def gen_large_increasing(rng):
    nums = list(range(1, 101))
    return {"nums": nums, "k": 8, "multiplier": 4}
