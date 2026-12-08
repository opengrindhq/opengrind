def random_big(rng):
    return {"n": rng.int(900_000_000, 1_000_000_000)}


def smooth_big(rng):
    n = 1
    while True:
        d = rng.int(2, 9)
        if n * d > 1_000_000_000:
            break
        n *= d
    return {"n": n}


def nines_power(rng):
    return {"n": 3 ** 18}
