"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

VALUES = [v for v in range(-10, 11)]


def random_ten(rng):
    # Ten distinct values from -10 to 10: the largest list the statement allows, so 1,024 subsets.
    return {"nums": rng.sample(VALUES, 10)}


def spread_ten(rng):
    # Ten values spread across the range, with zero and both signs present.
    return {"nums": [-10, -7, -3, -1, 0, 2, 4, 6, 8, 10]}
