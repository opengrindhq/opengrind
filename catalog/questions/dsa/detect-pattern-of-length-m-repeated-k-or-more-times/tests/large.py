"""Generators for the large tests. Each takes the harness's seeded rng (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_small_values(rng):
    # Values from 1 to 3 repeat often, so the answer depends on the block length picked.
    arr = [rng.int(1, 3) for _ in range(100)]
    return {"arr": arr, "m": rng.int(1, 4), "k": rng.int(2, 5)}


def high_values_repeat(rng):
    # A block of 7 values near the top of the range, repeated 14 times across the whole array.
    return {"arr": [i % 7 + 94 for i in range(100)], "m": 7, "k": 14}


def near_miss_long(rng):
    # The block 1, 2, 3 repeated 33 times, then a 9: 34 copies would need 102 values, so asking for 34 must fail.
    arr = [i % 3 + 1 for i in range(99)] + [9]
    return {"arr": arr, "m": 3, "k": 34}
