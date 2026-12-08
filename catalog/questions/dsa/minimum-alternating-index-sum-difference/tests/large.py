N = 100_000


def random_row(rng):
    return {"nums": [rng.int(-10_000, 10_000) for _ in range(N)]}


def all_equal_row(rng):
    return {"nums": [10_000] * N}


def alternating_row(rng):
    # Zeros at even positions, the largest value at odd positions.
    return {"nums": [0 if i % 2 == 0 else 10_000 for i in range(N)]}
