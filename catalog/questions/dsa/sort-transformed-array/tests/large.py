"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def _sorted_values(rng, n):
    return sorted(rng.int(-100, 100) for _ in range(n))


def random_curve(rng):
    # 200 sorted values with random coefficients.
    return {"nums": _sorted_values(rng, 200), "a": rng.int(-100, 100), "b": rng.int(-100, 100), "c": rng.int(-100, 100)}


def extremes(rng):
    # The two halves sit at the ends of the range, with a curve that is largest at both extremes.
    return {"nums": [-100] * 100 + [100] * 100, "a": -100, "b": 100, "c": 100}


def steep_upward(rng):
    # A steep upward-opening curve, turning near the middle of the values.
    return {"nums": _sorted_values(rng, 200), "a": 100, "b": -100, "c": -100}
