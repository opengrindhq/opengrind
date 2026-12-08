"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def all_distinct(rng):
    return {"nums": rng.sample(range(0, 101), 100)}


def pairs_only(rng):
    values = rng.sample(range(0, 101), 50)
    nums = values + values
    rng.shuffle(nums)
    return {"nums": nums}


def random_values(rng):
    return {"nums": [rng.int(0, 100) for _ in range(100)]}


def few_values(rng):
    return {"nums": [rng.int(0, 5) for _ in range(100)]}
