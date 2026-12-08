"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""

N = 3000


def is_prime(k):
    if k < 2:
        return False
    d = 2
    while d * d <= k:
        if k % d == 0:
            return False
        d += 1
    return True


def all_free(rng):
    return {"arr": [-1] * N}


def prime_fixed(rng):
    arr = [-1] * N
    for m in range(2, N + 1):
        if is_prime(m) and rng.int(0, 1) == 1:
            arr[m - 1] = rng.int(0, m - 1)
    return {"arr": arr}


def prime_top(rng):
    arr = [-1] * N
    for m in range(2, N + 1):
        if is_prime(m):
            arr[m - 1] = m - 1
    return {"arr": arr}
