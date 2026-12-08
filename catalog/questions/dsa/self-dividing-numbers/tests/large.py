"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_window(rng):
    left = rng.int(1, 9_000)
    return {"left": left, "right": rng.int(left, 10_000)}


def random_tail(rng):
    left = rng.int(9_000, 10_000)
    return {"left": left, "right": rng.int(left, 10_000)}
