N = 5000


def random_row(rng):
    return {"arr": [rng.int(-10**9, 10**9) for _ in range(N)]}


def small_range(rng):
    # Many repeats of the same few values, so the largest value often appears several times.
    return {"arr": [rng.int(-50, 50) for _ in range(N)]}


def edge_values(rng):
    # Values at the limits: the largest value and the value just below it, hidden among random ones.
    arr = [rng.int(-10**9, 10**9) for _ in range(N - 2)] + [10**9, 10**9 - 1]
    rng.shuffle(arr)
    return {"arr": arr}


def all_equal_row(rng):
    return {"arr": [rng.int(-10**9, 10**9)] * N}
