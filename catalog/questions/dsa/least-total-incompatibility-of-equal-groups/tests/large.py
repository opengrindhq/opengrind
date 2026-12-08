"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 16


def doubled_sixteen(rng):
    # Values 1 to 8, each twice, so every group of four can avoid repeats.
    nums = list(range(1, 9)) * 2
    rng.shuffle(nums)
    return {"nums": nums, "k": 4}


def random_sixteen(rng):
    # Sixteen random values, each from 1 to 16, split into two groups of eight.
    return {"nums": [rng.int(1, N) for _ in range(N)], "k": 2}


def permuted_sixteen(rng):
    # Every value from 1 to 16 once, in random order, split into two groups of eight.
    nums = list(range(1, N + 1))
    rng.shuffle(nums)
    return {"nums": nums, "k": 2}
