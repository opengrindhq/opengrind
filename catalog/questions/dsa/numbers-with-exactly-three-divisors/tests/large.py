def limit_row(rng):
    return {'n': 1_000_000_000}


def random_large(rng):
    return {'n': rng.int(900_000_000, 1_000_000_000)}


def random_mid(rng):
    return {'n': rng.int(4, 1_000_000_000)}
