N = 100000


def random_digits(rng):
    return {"s": "".join(str(rng.int(0, 9)) for _ in range(N))}


def alternating_digits(rng):
    return {"s": "01" * 50000}


def all_nines(rng):
    return {"s": "9" * N}
