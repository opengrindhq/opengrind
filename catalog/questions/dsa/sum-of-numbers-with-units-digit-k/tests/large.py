"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here.

The totals are at the limit (3000); the digits are fixed so each input is different from the others."""


def max_nines(rng):
    return {"num": 3000, "k": 9}


def odd_total(rng):
    return {"num": 2997, "k": 7}


def impossible(rng):
    return {"num": 2997, "k": 2}
