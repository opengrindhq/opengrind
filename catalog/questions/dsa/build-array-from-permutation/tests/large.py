"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_permutation(rng):
    # Every value from 0 to 999 once, shuffled.
    nums = list(range(1000))
    rng.shuffle(nums)
    return {"nums": nums}


def reversed_max(rng):
    # Every value from 0 to 999 once, in reverse order.
    return {"nums": list(range(999, -1, -1))}


def rotation_max(rng):
    # Every value from 0 to 999 once, each one shifted 137 places along.
    return {"nums": [(i + 137) % 1000 for i in range(1000)]}
