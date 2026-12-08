def random_ellipse(rng):
    return dict(a=rng.int(1, 1000000) / 100.0, b=rng.int(1, 1000000) / 100.0)


def corner_ellipse(rng):
    return dict(a=10000.0, b=rng.int(1, 1000000) / 100.0)
