N = 100000


def max_random(rng):
    return {"nums": [rng.int(-10000, 10000) for _ in range(N)]}


def max_full(rng):
    return {"nums": [10000] * N}


def max_alternating(rng):
    return {"nums": [10000 if i % 2 == 0 else -10000 for i in range(N)]}
