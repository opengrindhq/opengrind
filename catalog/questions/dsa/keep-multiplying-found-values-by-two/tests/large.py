"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

POWERS = [1, 2, 4, 8, 16, 32, 64, 128, 256, 512]


def shuffled_powers(rng):
    # The whole chain from 1 is in the list, somewhere among 990 random values, at the full length.
    nums = POWERS + [rng.int(1, 1000) for _ in range(990)]
    rng.shuffle(nums)
    return {"nums": nums, "original": 1}


def random_values(rng):
    return {"nums": [rng.int(1, 1000) for _ in range(1000)], "original": rng.int(1, 1000)}


def full_and_top(rng):
    # Every value at the limit: the list holds 1,000 copies of the largest value, and the answer is 2,000.
    return {"nums": [1000] * 1000, "original": 1000}
