"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def distinct_eight(rng):
    # Eight different values, the longest list allowed: 40,320 arrangements.
    return {"nums": rng.sample(range(-10, 11), 8)}


def random_eight(rng):
    # Eight values from the full range, so repeats are likely and many arrangements repeat.
    return {"nums": [rng.int(-10, 10) for _ in range(8)]}
