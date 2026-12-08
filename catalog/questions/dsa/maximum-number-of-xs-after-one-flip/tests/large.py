def random_string(rng):
    return dict(s=''.join('XY'[rng.int(0, 1)] for _ in range(200000)))


def all_y(rng):
    return dict(s='Y' * 200000)


def all_x(rng):
    return dict(s='X' * 200000)
