N = 100_000


def random_row(rng):
    return {"nums": [rng.int(1, 10**9) for _ in range(N)]}


def full_row(rng):
    return {"nums": [10**9] * N}


def powers_row(rng):
    # Each value is a multiple of 1024, so it takes many halvings to reach an odd value.
    return {"nums": [rng.int(1, 1000) * 1024 for _ in range(N)]}
