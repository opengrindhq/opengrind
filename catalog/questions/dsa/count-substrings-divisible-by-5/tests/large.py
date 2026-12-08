N = 100_000


def random_digits(rng):
    return {'s': ''.join(str(rng.int(0, 9)) for _ in range(N))}


def all_zeros(rng):
    return {'s': '0' * N}


def ones_then_five(rng):
    return {'s': '1' * (N - 1) + '5'}
