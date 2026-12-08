"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def full_row(rng):
    # Every value is the largest allowed, so every value repeats and nothing is unique.
    return {"nums": [100] * 100}


def random_row(rng):
    return {"nums": [rng.int(1, 100) for _ in range(100)]}


def permutation_row(rng):
    # Each value from 1 to 100 appears exactly once.
    return {"nums": rng.sample(list(range(1, 101)), 100)}


def half_doubled(rng):
    # Sixty different values; the first forty are doubled, the other twenty appear once.
    values = rng.sample(list(range(1, 101)), 60)
    nums = values + values[:40]
    rng.shuffle(nums)
    return {"nums": nums}
