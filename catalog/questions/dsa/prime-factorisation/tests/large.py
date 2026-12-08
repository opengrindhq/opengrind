N = 10**12


def random_number(rng):
    return {"n": rng.int(2, N)}


def semiprime_pair(rng):
    # 999961 times 999983, both prime.
    return {"n": 999944000663}


def square_of_prime(rng):
    # 999961 squared.
    return {"n": 999922001521}
