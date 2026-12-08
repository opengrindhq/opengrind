"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_low(rng):
    # Digits from 0 to 5 only: many hours are valid, so the minutes decide the answer.
    return {"arr": [rng.int(0, 5) for _ in range(4)]}


def random_full(rng):
    # Digits anywhere from 0 to 9, the whole range.
    return {"arr": [rng.int(0, 9) for _ in range(4)]}


def random_lean(rng):
    # The first digit is never above 2, so an hour is possible more often.
    return {"arr": [rng.int(0, 2)] + [rng.int(0, 9) for _ in range(3)]}
