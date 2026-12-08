"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_values(rng):
    # A hundred values from zero to fifty, with random limits inside their ranges.
    nums = [rng.int(0, 50) for _ in range(100)]
    return {"nums": nums, "index_difference": rng.int(0, 100), "value_difference": rng.int(0, 50)}


def half_split(rng):
    # Low values first, high values second; the index limit is exactly half the array.
    return {"nums": [0] * 50 + [50] * 50, "index_difference": 50, "value_difference": 50}


def flat(rng):
    # Every value is the same, so no two values differ by 1: the answer is [-1, -1].
    return {"nums": [25] * 100, "index_difference": 0, "value_difference": 1}
