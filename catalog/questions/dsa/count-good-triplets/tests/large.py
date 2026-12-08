"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_values(rng):
    # 100 random values in range, with limits picked at random across their full range.
    arr = [rng.int(0, 1000) for _ in range(100)]
    return {"arr": arr, "a": rng.int(0, 1000), "b": rng.int(0, 1000), "c": rng.int(0, 1000)}


def wide_open(rng):
    # 100 random values, every limit at 1000: almost every triple is good.
    arr = [rng.int(0, 1000) for _ in range(100)]
    return {"arr": arr, "a": 1000, "b": 1000, "c": 1000}


def zigzag(rng):
    # Values alternate between 0 and 1000, so many pairs match exactly.
    arr = [0 if i % 2 == 0 else 1000 for i in range(100)]
    return {"arr": arr, "a": 1000, "b": 0, "c": 1000}
