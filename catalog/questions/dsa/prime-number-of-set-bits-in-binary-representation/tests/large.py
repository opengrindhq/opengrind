"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. The ranges do not overlap, so no two random tests can repeat an input."""


def random_window_a(rng):
    left = rng.int(400000, 500000)
    return {"left": left, "right": left + rng.int(9000, 10000)}


def random_window_b(rng):
    left = rng.int(600000, 700000)
    return {"left": left, "right": left + rng.int(0, 10000)}


def top_window(rng):
    # The widest window the limits allow, at the top of the range.
    return {"left": 990000, "right": 1000000}
