def random_list(rng):
    return {"numbers": [rng.int(1, 1000000000) for _ in range(50)]}


def near_limits(rng):
    return {"numbers": [1000000000 - rng.int(0, 1000) for _ in range(50)]}
