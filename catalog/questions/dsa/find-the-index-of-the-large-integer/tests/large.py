"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

N = 200000


def random_spot(rng):
    # A common value, a larger one, and the larger one at a random position.
    base = rng.int(1, 99)
    large = rng.int(base + 1, 100)
    arr = [base] * N
    arr[rng.int(0, N - 1)] = large
    return {"reader": arr}


def middle_odd(rng):
    # An odd length, with the larger value in the middle position.
    n = N - 1
    base = rng.int(1, 50)
    arr = [base] * n
    arr[n // 2] = rng.int(base + 1, 100)
    return {"reader": arr}


def last_index(rng):
    # The larger value is the very last one.
    base = rng.int(1, 99)
    arr = [base] * N
    arr[N - 1] = rng.int(base + 1, 100)
    return {"reader": arr}
