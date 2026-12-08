N = 100000


def random_row(rng):
    return {"strengths": [rng.int(0, 1000000000) for _ in range(N)]}


def rising_row(rng):
    return {"strengths": list(range(N))}


def full_row(rng):
    return {"strengths": [1000000000] * N}
