"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_large(rng):
    a = sorted(rng.int(0, 999999999) for _ in range(10000))
    b = sorted(rng.int(0, 999999999) for _ in range(10000))
    return {"a": a, "b": b, "k": rng.int(10000, 20000)}


def random_skewed(rng):
    # One long array and one short one, so the cut must fall deep inside the long array.
    a = sorted(rng.int(0, 999999999) for _ in range(10000))
    b = [rng.int(0, 999999999)]
    return {"a": a, "b": b, "k": rng.int(1, 10001)}


def all_equal_large(rng):
    # Every value at the top of the range, so every element of both arrays is the same.
    top = 999999999
    return {"a": [top] * 10000, "b": [top] * 9999, "k": rng.int(1, 19999)}
