N = 2000


def big_random(rng):
    return {'nums': [rng.int(-1000000000, 1000000000) for _ in range(N)], 'passes': rng.int(0, N)}


def big_full_run(rng):
    return {'nums': [rng.int(-1000000000, 1000000000) for _ in range(N)], 'passes': N}


def big_reversed(rng):
    return {'nums': [1000000000 - i * 1000000 for i in range(N)], 'passes': 1000}
