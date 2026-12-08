N = 100_000


def random_ranges(rng):
    low = []
    high = []
    for _ in range(N):
        a = rng.int(0, 100_000)
        low.append(a)
        high.append(rng.int(a, 100_000))
    return {"low": low, "high": high}


def full_ranges(rng):
    return {"low": [0] * N, "high": [100_000] * N}


def capped_ranges(rng):
    return {"low": [rng.int(0, 60_000) for _ in range(N)], "high": [100_000] * N}
