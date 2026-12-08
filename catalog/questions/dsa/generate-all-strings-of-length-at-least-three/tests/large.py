# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.
# Seven distinct characters is the largest input allowed.


def random_lowercase(rng):
    return {'chars': rng.sample(list('abcdefghijklmnopqrstuvwxyz'), 7)}


def random_symbols(rng):
    return {'chars': rng.sample(list('!#$%&*+-0123456789'), 7)}


def random_mixed(rng):
    return {'chars': rng.sample(list('ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789'), 7)}
