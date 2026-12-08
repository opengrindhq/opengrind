N = 10_000
K = 10_000


def large_k_random(rng):
    return {"nums": [rng.int(-100, 100) for _ in range(N)], "k": K}


def large_all_negative(rng):
    return {"nums": [rng.int(-100, -1) for _ in range(N)], "k": K}
