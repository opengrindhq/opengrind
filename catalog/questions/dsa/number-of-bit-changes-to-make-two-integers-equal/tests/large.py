"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def subset_pair(rng):
    # n is large and k keeps some of its 1 bits, so the answer is a real count.
    n = rng.int(500_000, 1_000_000)
    k = n & rng.int(1, 1_000_000)
    if k == 0:
        k = n & -n
    return {"n": n, "k": k}


def beyond_pair(rng):
    # k is above n, so it cannot keep only bits that n has.
    n = rng.int(1, 999_999)
    k = rng.int(n + 1, 1_000_000)
    return {"n": n, "k": k}
