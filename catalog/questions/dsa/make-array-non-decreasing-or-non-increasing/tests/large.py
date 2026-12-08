N = 100_000


def random_row(rng):
    return {"nums": [rng.int(-10_000, 10_000) for _ in range(N)]}


def zigzag_row(rng):
    return {"nums": [-10_000 if i % 2 == 0 else 10_000 for i in range(N)]}


def ramp_row(rng):
    return {"nums": [i * 20_000 // N - 10_000 for i in range(N)]}
