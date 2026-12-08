def random_small(rng):
    rows = rng.int(2, 6)
    cols = rng.int(2, 6)
    return {"matrix": [[rng.int(-3, 3) for _ in range(cols)] for _ in range(rows)]}


def random_full(rng):
    return {"matrix": [[rng.int(-100000, 100000) for _ in range(50)] for _ in range(50)]}


def zeros_full(rng):
    return {"matrix": [[0 for _ in range(50)] for _ in range(50)]}


def limits_full(rng):
    return {"matrix": [[100000 for _ in range(50)] for _ in range(50)]}
