N = 10000


def random_row(rng):
    return {"arr": [rng.int(0, 1000) for _ in range(N)]}


def powers_row(rng):
    # Every power of two up to 512 appears, so each one is needed and the answer is 10.
    arr = [1 << k for k in range(10)]
    while len(arr) < N:
        arr.append(1 << rng.int(0, 9))
    rng.shuffle(arr)
    return {"arr": arr}


def limit_row(rng):
    return {"arr": [1000] * N}
