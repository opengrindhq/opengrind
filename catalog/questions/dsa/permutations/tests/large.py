"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

VALUES = list(range(-10, 11))


def random_six(rng):
    # Six different values from -10 to 10: 720 orderings, the most this question allows.
    return {"nums": rng.sample(VALUES, 6)}
