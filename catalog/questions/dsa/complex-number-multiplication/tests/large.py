"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def _text(real, imag):
    # A negative imaginary part reads as "+-2i", the same form the statement uses.
    return f"{real}+{imag}i"


def random_pair(rng):
    return {
        "num1": _text(rng.int(-100, 100), rng.int(-100, 100)),
        "num2": _text(rng.int(-100, 100), rng.int(-100, 100)),
    }


def corner_pair(rng):
    # Every part sits at or near the ends of its range, so the sums reach their largest and smallest values.
    ends = [-100, -99, 99, 100]
    return {
        "num1": _text(rng.sample(ends, 1)[0], rng.sample(ends, 1)[0]),
        "num2": _text(rng.sample(ends, 1)[0], rng.sample(ends, 1)[0]),
    }
