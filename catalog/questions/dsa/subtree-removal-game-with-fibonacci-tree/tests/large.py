N = 100_000


def max_order(rng):
    return {"n": N}


def random_order(rng):
    return {"n": rng.int(50_000, 99_998)}


def near_max_order(rng):
    return {"n": rng.int(99_990, 99_999)}
