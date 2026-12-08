def random_max(rng):
    return {"days": 100000, "window": 100000, "costs": [rng.int(0, 1000000000) for _ in range(199999)]}


def rising_max(rng):
    return {"days": 100000, "window": 100000, "costs": [i for i in range(199999)]}


def full_max(rng):
    return {"days": 100000, "window": 100000, "costs": [1000000000] * 199999}
