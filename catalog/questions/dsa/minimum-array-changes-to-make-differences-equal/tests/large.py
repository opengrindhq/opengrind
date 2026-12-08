"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_array(rng):
    # A random even length near the limit, with a random limit k and values anywhere from 0 to k.
    n = 2 * rng.int(40000, 50000)
    k = rng.int(1, 100000)
    return {"nums": [rng.int(0, k) for _ in range(n)], "k": k}


def all_zeros(rng):
    # Every pair is already equal, at the largest length the limits allow.
    return {"nums": [0] * 100000, "k": 100000}


def wide_values(rng):
    # The largest length, with values spread over the full range up to the limit.
    return {"nums": [rng.int(0, 100000) for _ in range(100000)], "k": 100000}
