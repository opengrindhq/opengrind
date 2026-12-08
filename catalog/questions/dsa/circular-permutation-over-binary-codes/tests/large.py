"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_start_11(rng):
    # The longest loop that CI can store the answer for, starting from a random number of its range.
    return {"n": 11, "start": rng.int(0, 2047)}
