def large_all_identical_k(rng):
    k = rng.int(1, 100)
    return {"nums": [k] * 100, "k": k}


def large_random_valid(rng):
    k = 10
    return {"nums": [rng.int(k, 100) for _ in range(100)], "k": k}


def large_random_with_smaller(rng):
    k = 50
    return {"nums": [rng.int(1, 100) for _ in range(100)], "k": k}
