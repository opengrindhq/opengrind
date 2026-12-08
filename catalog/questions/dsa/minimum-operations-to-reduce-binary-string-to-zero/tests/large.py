N = 500


def random_string(rng):
    return {"s": "".join(str(rng.int(0, 1)) for _ in range(N))}


def all_ones(rng):
    return {"s": "1" * N}


def single_bit(rng):
    return {"s": "1" + "0" * (N - 1)}
