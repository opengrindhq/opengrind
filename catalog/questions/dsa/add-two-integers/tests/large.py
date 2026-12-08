"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_pair(rng):
    # Any two inputs in the range.
    return {"num1": rng.int(-100, 100), "num2": rng.int(-100, 100)}


def near_limits(rng):
    # One input near the bottom of the range, the other near the top.
    return {"num1": rng.int(-100, -90), "num2": rng.int(90, 100)}


def random_limits(rng):
    # Both inputs drawn from the two ends of the range, so the total is far from zero.
    low = rng.int(-100, -95)
    high = rng.int(95, 100)
    if rng.int(0, 1) == 0:
        return {"num1": low, "num2": low}
    return {"num1": high, "num2": high}
