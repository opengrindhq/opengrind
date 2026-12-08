N = 2000


def large_random(rng):
    return {"nums": [rng.int(1, 2000) for _ in range(N)]}


def large_max_values(rng):
    return {"nums": [2000] * N}


def large_single_digits(rng):
    return {"nums": [rng.int(1, 9) for _ in range(N)]}
