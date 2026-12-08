N = 100000


def random_wide(rng):
    return {"nums": [rng.int(-1000000000, 1000000000) for _ in range(N)]}


def narrow_random(rng):
    return {"nums": [rng.int(1, 50000) for _ in range(N)]}


def all_same(rng):
    return {"nums": [1000000000] * N}
