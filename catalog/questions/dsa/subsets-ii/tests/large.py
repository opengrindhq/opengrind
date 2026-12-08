"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

SIZE = 10


def random_ten(rng):
    return {"nums": [rng.int(-10, 10) for _ in range(SIZE)]}


def distinct_ten(rng):
    # Ten different values: the full 1,024 subsets, with nothing to merge.
    return {"nums": rng.sample(range(-10, 11), SIZE)}


def two_values(rng):
    # Only -1 and 1 to pick from, so most subsets repeat and the merging does the work.
    return {"nums": [rng.int(0, 1) * 2 - 1 for _ in range(SIZE)]}
