"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def _expression(rng, left_digits):
    # Nine digits from 1 to 9 with one plus sign: ten characters, the longest the constraints allow.
    digits = [str(rng.int(1, 9)) for _ in range(9)]
    return "".join(digits[:left_digits]) + "+" + "".join(digits[left_digits:])


def split_middle(rng):
    return {"expression": _expression(rng, 4)}


def long_left_run(rng):
    return {"expression": _expression(rng, 8)}


def short_left_run(rng):
    return {"expression": _expression(rng, 1)}
