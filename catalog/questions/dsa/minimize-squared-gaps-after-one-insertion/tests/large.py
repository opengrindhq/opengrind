N = 100000


def random_row(rng):
    return {"nums": [rng.int(-10000, 10000) for _ in range(N)]}


def zigzag_row(rng):
    return {"nums": [-10000 if i % 2 == 0 else 10000 for i in range(N)]}


def full_row(rng):
    return {"nums": [-10000] * N}
