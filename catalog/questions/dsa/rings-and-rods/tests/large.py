"""Generators for the random tests. Each takes the harness's seeded rng (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_small(rng):
    n = rng.int(1, 12)
    rings = ""
    for _ in range(n):
        rings += "RGB"[rng.int(0, 2)] + str(rng.int(0, 9))
    return {"rings": rings}


def random_max(rng):
    # 100 rings, the most the statement allows, so the string is 200 characters long.
    rings = ""
    for _ in range(100):
        rings += "RGB"[rng.int(0, 2)] + str(rng.int(0, 9))
    return {"rings": rings}
