"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_18(rng):
    return {"n": str(rng.int(10 ** 17, 10 ** 18 - 1))}


def random_17(rng):
    return {"n": str(rng.int(10 ** 16, 10 ** 17 - 1))}


def nines_prefix(rng):
    # Nine nines, then nine random digits: the nearest palindrome sits far away in the lower digits.
    return {"n": "9" * 9 + str(rng.int(0, 10 ** 9 - 1)).zfill(9)}
