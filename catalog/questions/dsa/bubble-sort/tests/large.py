N = 100


def random_row(rng):
    return {"arr": [rng.int(0, 1000) for _ in range(N)]}


def reversed_row(rng):
    return {"arr": [1000 - i * 10 for i in range(N)]}


def limit_row(rng):
    return {"arr": [1000 if i % 3 == 0 else 0 for i in range(N)]}
