"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_small(rng):
    n = rng.int(1, 50)
    return {"nums": [rng.int(0, 50) for _ in range(n)], "k": rng.int(0, 63)}


def random_full(rng):
    # The longest allowed array with values across the whole range; k is high, so the search runs long.
    return {"nums": [rng.int(0, 50) for _ in range(50)], "k": rng.int(40, 63)}


def sparse_full(rng):
    # Mostly zeros with three set values: the shortest run is usually one of those values.
    nums = [0] * 50
    for _ in range(3):
        nums[rng.int(0, 49)] = rng.int(1, 50)
    return {"nums": nums, "k": rng.int(1, 63)}
