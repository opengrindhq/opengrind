N = 100000


def random_large(rng):
    return {"arr": [rng.int(-1000000000, 1000000000) for _ in range(N)]}


def descending_large(rng):
    # Strictly falling from 10^9 down to about minus 10^9, so the largest and smallest sit at the two ends.
    return {"arr": [1000000000 - i * 20000 for i in range(N)]}


def extremes_large(rng):
    # Random values, with the largest and smallest possible values placed at random positions.
    arr = [rng.int(-999999999, 999999999) for _ in range(N)]
    arr[rng.int(0, N - 1)] = 1000000000
    arr[rng.int(0, N - 1)] = -1000000000
    return {"arr": arr}
