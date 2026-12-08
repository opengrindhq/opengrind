def random_jar(rng):
    return {'n': rng.int(9000, 10000), 'k': rng.int(1, 10000)}


def over_jar(rng):
    n = rng.int(1, 9999)
    return {'n': n, 'k': rng.int(n + 1, 10000)}


def big_request(rng):
    return {'n': 10000, 'k': rng.int(1, 9999)}
