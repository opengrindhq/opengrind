"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def many_twos(rng):
    # A thousand 2s: the product is 2 to the power 1000, far beyond 32 bits, and still positive.
    return {"nums": [2] * 1000}


def random_values(rng):
    # A thousand numbers from -100 to 100. Zeros are likely, so the answer is often 0.
    return {"nums": [rng.int(-100, 100) for _ in range(1000)]}


def nonzero_values(rng):
    # A thousand numbers from 1 to 100, each with a random sign: the answer depends only on the signs.
    return {"nums": [rng.int(1, 100) * (1 if rng.int(0, 1) == 0 else -1) for _ in range(1000)]}
