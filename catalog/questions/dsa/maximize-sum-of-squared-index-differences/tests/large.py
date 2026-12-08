N = 10000


def random_values(rng):
    return {"x": [rng.int(1, 100000) for _ in range(N)]}


def rising_values(rng):
    return {"x": [i * 10 + 1 for i in range(N)]}


def full_max(rng):
    return {"x": [100000] * N}
