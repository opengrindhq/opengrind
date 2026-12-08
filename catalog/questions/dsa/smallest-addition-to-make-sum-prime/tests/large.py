N = 100_000


def random_row(rng):
    return {"values": [rng.int(0, 10_000) for _ in range(N)]}


def full_row(rng):
    return {"values": [10_000] * N}


def zeros_row(rng):
    return {"values": [0] * N}
