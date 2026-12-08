N = 100


def random_row(rng):
    return {'nums': [rng.int(-10000, 10000) for _ in range(N)]}


def progression_row(rng):
    # One long arithmetic progression, so every triple is a progression and the nesting goes deep.
    step = rng.int(-100, 100)
    if step >= 0:
        start = rng.int(-10000, 10000 - 99 * step)
    else:
        start = rng.int(-10000 - 99 * step, 10000)
    return {'nums': [start + step * i for i in range(N)]}


def full_row(rng):
    # Every value at the limit: all triples are progressions with difference zero.
    return {'nums': [10000] * N}
