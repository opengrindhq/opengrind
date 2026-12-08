def max_random(rng):
    return {"n": 8, "m": 8, "k": rng.int(20, 50)}


def max_full(rng):
    return {"n": 8, "m": 8, "k": 64}


def max_thin(rng):
    return {"n": 8, "m": 7, "k": rng.int(40, 56)}
