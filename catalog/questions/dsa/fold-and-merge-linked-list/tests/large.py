N = 100_000


def random_list(rng):
    return {"head": [rng.int(-10_000, 10_000) for _ in range(N)]}


def max_values(rng):
    return {"head": [10_000] * N}


def min_values(rng):
    return {"head": [-10_000] * N}
