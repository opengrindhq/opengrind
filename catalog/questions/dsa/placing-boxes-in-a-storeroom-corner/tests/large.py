"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_storeroom(rng):
    return {"n": rng.int(10**8, 10**9)}


def big_pile(rng):
    # One box past a full pyramid of k layers, with k near the largest that fits the limit.
    k = rng.int(1000, 1700)
    pyramid = k * (k + 1) * (k + 2) // 6
    return {"n": pyramid + rng.int(1, k)}
