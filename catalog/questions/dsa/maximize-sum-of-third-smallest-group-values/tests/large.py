N = 1000


def random_row(rng):
    return {"nums": [rng.int(0, 1000000000) for _ in range(N)]}


def rising_row(rng):
    return {"nums": [i * 1000000 for i in range(N)]}


def full_row(rng):
    return {"nums": [1000000000] * N}
