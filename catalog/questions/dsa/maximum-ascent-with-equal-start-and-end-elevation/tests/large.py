def random_case(rng):
    return {"days": 100000, "up": rng.int(1, 10000), "down": rng.int(1, 10000)}


def ones_row(rng):
    return {"days": 100000, "up": 1, "down": 1}


def wide_down(rng):
    return {"days": 100000, "up": 10000, "down": rng.int(1, 9998)}
