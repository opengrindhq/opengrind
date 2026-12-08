N = 100000


def random_row(rng):
    return {"nums": [rng.int(-1000000000, 1000000000) for _ in range(N)]}


def rising_row(rng):
    return {"nums": [i * 20000 - 1000000000 for i in range(N)]}


def flat_row(rng):
    return {"nums": [1000000000] * N}
