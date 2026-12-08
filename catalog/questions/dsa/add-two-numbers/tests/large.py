"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def _number(rng, length):
    # Least significant digit first. The last node is never 0, so no list has a leading zero.
    digits = [rng.int(0, 9) for _ in range(length - 1)]
    digits.append(rng.int(1, 9))
    return digits


def random_digits(rng):
    return {"l1": _number(rng, 100), "l2": _number(rng, 100)}


def random_skewed(rng):
    return {"l1": _number(rng, 100), "l2": _number(rng, rng.int(1, 40))}
