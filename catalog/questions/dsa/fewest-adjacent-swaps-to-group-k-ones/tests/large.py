"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def sparse_large(rng):
    # About one position in ten holds a one, so the ones are spread out and most windows are costly.
    nums = [1 if rng.int(1, 10) == 1 else 0 for _ in range(100000)]
    k = rng.int(1, min(nums.count(1), 5000))
    return {"nums": nums, "k": k}


def dense_large(rng):
    # About nine positions in ten hold a one, so the windows are close to each other.
    nums = [0 if rng.int(1, 10) == 1 else 1 for _ in range(100000)]
    k = rng.int(1, min(nums.count(1), 9000))
    return {"nums": nums, "k": k}


def all_ones_large(rng):
    # Every position is a one and k is the whole count: the answer is 0 at the full length.
    return {"nums": [1] * 100000, "k": 100000}
