N = 100_000


def random_mix(rng):
    return {"nums": [rng.int(-1000000000, 1000000000) for _ in range(N)]}


def all_odd(rng):
    return {"nums": [2 * rng.int(-500000000, 499999999) + 1 for _ in range(N)]}


def all_even(rng):
    return {"nums": [1000000000] * N}
