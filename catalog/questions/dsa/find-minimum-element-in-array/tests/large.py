N = 100_000


def random_row(rng):
    return {'nums': [rng.int(-1_000_000_000, 1_000_000_000) for _ in range(N)]}


def rising_row(rng):
    return {'nums': [-1_000_000_000 + i * 20_000 for i in range(N)]}


def constant_row(rng):
    return {'nums': [-1_000_000_000] * N}


def falling_row(rng):
    return {'nums': [1_000_000_000 - i * 20_000 for i in range(N)]}
