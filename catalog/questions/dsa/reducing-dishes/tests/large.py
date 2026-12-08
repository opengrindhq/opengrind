def random_dishes(rng):
    return {"satisfaction": [rng.int(-1000, 1000) for _ in range(500)]}


def mostly_positive(rng):
    return {"satisfaction": [rng.int(-100, 1000) for _ in range(500)]}


def all_max(rng):
    return {"satisfaction": [1000] * 500}
