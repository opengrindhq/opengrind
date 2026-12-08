"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

LENGTH = 1000


def ramp(rng):
    # Strictly increasing from 1 up to the value limit: nothing needs removing.
    return {"nums": [i + 1 for i in range(LENGTH)]}


def random_values(rng):
    return {"nums": [rng.int(1, 1000) for _ in range(LENGTH)]}


def one_dip(rng):
    # A ramp with one value dropped to 1 in the second half. Removing that single value fixes it.
    nums = [i + 1 for i in range(LENGTH)]
    nums[rng.int(500, 998)] = 1
    return {"nums": nums}
