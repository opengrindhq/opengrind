N = 100_000


def random_big(rng):
    return {"a": [rng.int(1, 1_073_741_824) for _ in range(N)]}


def all_max(rng):
    return {"a": [1_073_741_824] * N}


def sparse_bits(rng):
    return {"a": [1 << rng.int(0, 30) for _ in range(N)]}
