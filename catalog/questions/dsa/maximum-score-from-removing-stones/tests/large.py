"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_piles(rng):
    return {"a": rng.int(1, 100_000), "b": rng.int(1, 100_000), "c": rng.int(1, 100_000)}


def near_equal(rng):
    # Two piles of almost the same size and a third that can be anything.
    a = rng.int(90_000, 100_000)
    return {"a": a, "b": rng.int(a - 5, a), "c": rng.int(1, 100_000)}


def dominant(rng):
    # One pile at the limit beside two small piles: the two small piles decide the score.
    return {"a": 100_000, "b": rng.int(1, 10), "c": rng.int(1, 10)}
