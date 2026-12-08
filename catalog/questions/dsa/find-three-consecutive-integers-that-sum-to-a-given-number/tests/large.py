"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def large_multiple(rng):
    # A multiple of 3 anywhere up to 10^15 - 1: always has an answer.
    return {"num": 3 * rng.int(0, 333_333_333_333_333)}


def large_other(rng):
    # One or two more than a multiple of 3: never has an answer.
    return {"num": 3 * rng.int(0, 333_333_333_333_332) + rng.int(1, 2)}
