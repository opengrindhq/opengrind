N = 100_000


# Mixed signs over the full value range, with k near zero so the answer depends on a long balanced stretch.
def random_row(rng):
    return {"nums": [rng.int(-10_000, 10_000) for _ in range(N)], "k": rng.int(-20_000, 20_000)}


# All positive, so the answer is a run of moderate length found by many starts.
def positive_row(rng):
    return {"nums": [rng.int(1, 10_000) for _ in range(N)], "k": rng.int(100_000_000, 400_000_000)}


# Every number at the limit and k at its limit: the whole array fits.
def full_row(rng):
    return {"nums": [10_000] * N, "k": 1_000_000_000}
