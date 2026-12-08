"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def near_top(rng):
    return {"num": rng.int(999_000_000, 10**9)}


def random_num(rng):
    return {"num": rng.int(1, 10**9)}


def square_gap(rng):
    # num + 1 is a perfect square, so one pair has no gap at all.
    k = rng.int(2, 31622)
    return {"num": k * k - 1}
