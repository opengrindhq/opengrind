N = 100_000


def random_row(rng):
    return {"nums": [rng.int(-1_000_000_000, 1_000_000_000) for _ in range(N)]}


def descending_row(rng):
    return {"nums": [1_000_000_000 - i * 9_000 for i in range(N)]}


def extremes_row(rng):
    return {"nums": [1_000_000_000 if rng.int(0, 1) else -1_000_000_000 for _ in range(N - 1)]}
