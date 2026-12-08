N_LIMIT = 1000000000


def near_limit(rng):
    return {'n': rng.int(999000000, N_LIMIT), 'i': rng.int(25, 30)}


def random_value(rng):
    return {'n': rng.int(0, N_LIMIT), 'i': rng.int(0, 30)}
