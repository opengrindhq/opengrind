N = 100000


def random_row(rng):
    return {'nums': [rng.int(0, 10000) for _ in range(N)]}


def rising_row(rng):
    # Values climb steadily from 0 to just under 10000.
    return {'nums': [i * 10000 // N for i in range(N)]}


def full_row(rng):
    # Every value at the limit: the largest possible answer.
    return {'nums': [10000] * N}


def spread_peaks(rng):
    # Two large values far apart among zeros, so their neighbours decide the answer.
    nums = [0] * N
    a = rng.int(0, N // 2 - 2)
    b = rng.int(N // 2, N - 1)
    nums[a] = 10000
    nums[b] = 9999
    return {'nums': nums}
