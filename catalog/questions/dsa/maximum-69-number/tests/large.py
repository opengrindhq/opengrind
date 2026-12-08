"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def four_sixes_or_nines(rng):
    return {"num": [6696, 6966, 6999][rng.int(0, 2)]}


def leading_nine(rng):
    return {"num": [9666, 9969][rng.int(0, 1)]}
