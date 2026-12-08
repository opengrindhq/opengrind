N = 1000


def random_max(rng):
    return {'bowlers': [rng.int(1, 10000) for _ in range(N)], 'batsmen': [rng.int(1, 10000) for _ in range(N)]}


def rising_max(rng):
    return {'bowlers': [i * 10 + 1 for i in range(N)], 'batsmen': [10000 - i * 10 for i in range(N)]}


def all_outs(rng):
    return {'bowlers': [10000] * N, 'batsmen': [1] * N}


def random_small(rng):
    return {'bowlers': [rng.int(1, 5) for _ in range(N)], 'batsmen': [rng.int(1, 5) for _ in range(N)]}
