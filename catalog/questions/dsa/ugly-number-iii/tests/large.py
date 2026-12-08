"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def dense_large(rng):
    # Numbers divisible by 2, 3 or 5 make up about 73 percent of all numbers, so n near the limit
    # gives an answer well into the hundreds of millions.
    return {"n": rng.int(900_000_000, 1_000_000_000), "a": 2, "b": 3, "c": 5}


def mixed_large(rng):
    # Divisible by 2, 3 or 7 for about 71 percent of numbers, so the answer stays under the bound.
    return {"n": rng.int(900_000_000, 1_000_000_000), "a": 2, "b": 3, "c": 7}
