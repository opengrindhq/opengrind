N = 10_000


def random_big(rng):
    return {"arr": [rng.int(0, 1_000_000_000) for _ in range(N)]}


def rising_big(rng):
    return {"arr": [i * 100_000 for i in range(N)]}


def falling_big(rng):
    return {"arr": [1_000_000_000 - i * 100_000 for i in range(N)]}
