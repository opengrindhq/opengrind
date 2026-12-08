"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_rungs(rng):
    # Scattered rungs up to the height limit, with a random climb limit near the average gap of 10000,
    # so some gaps need rungs and some do not.
    rungs = sorted(rng.sample(range(1, 10**9 + 1), 100000))
    return {"rungs": rungs, "dist": rng.int(5000, 15000)}


def spaced_rungs(rng):
    # Rungs every 10000, so every gap is wider than the climb limit of 9999.
    return {"rungs": [10000 * i for i in range(1, 100001)], "dist": 9999}


def unit_steps(rng):
    # Scattered rungs with the smallest climb limit, so almost every gap needs filling.
    rungs = sorted(rng.sample(range(1, 10**9 + 1), 100000))
    return {"rungs": rungs, "dist": 1}
