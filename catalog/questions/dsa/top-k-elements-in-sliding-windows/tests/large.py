N = 100000


def random_row(rng):
    return {"nums": [rng.int(-10000, 10000) for _ in range(N)], "size": 50000, "top": 10}


def rising_row(rng):
    # Values climb steadily, so each window's largest are its newest values.
    return {"nums": [i * 20000 // N - 10000 for i in range(N)], "size": 1000, "top": 5}


def full_row(rng):
    # Every value at the limit, so every window is the same.
    return {"nums": [10000] * N, "size": 99990, "top": 3}
