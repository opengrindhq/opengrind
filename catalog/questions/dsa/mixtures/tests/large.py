N = 100


def random_row(rng):
    return {'colors': [rng.int(0, 99) for _ in range(N)]}


def full_row(rng):
    return {'colors': [99] * N}


def wide_row(rng):
    return {'colors': [0 if i % 2 == 0 else 99 for i in range(N)]}
