N = 100000


def random_big(rng):
    return {"arr": [rng.int(-1000000000, 1000000000) for _ in range(N)]}


def distinct_big(rng):
    vals = list(range(1, N + 1))
    rng.shuffle(vals)
    return {"arr": vals}


def extremes_big(rng):
    return {"arr": [1000000000 if rng.int(0, 1) else -1000000000 for _ in range(N)]}
