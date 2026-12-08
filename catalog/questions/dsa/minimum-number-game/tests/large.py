"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_pool(rng):
    # 100 numbers, each from 1 to 100: the longest list allowed, with values anywhere in range.
    return {"nums": [rng.int(1, 100) for _ in range(100)]}


def full_descending(rng):
    # Every value from 100 down to 1, once each: the longest list, falling steadily.
    return {"nums": [100 - i for i in range(100)]}


def all_top(rng):
    # 100 copies of the largest value: every pick is equal to every other.
    return {"nums": [100] * 100}
