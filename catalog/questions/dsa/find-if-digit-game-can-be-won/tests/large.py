"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def tie_large(rng):
    # 50 nines total 450, and 45 tens total 450: the two groups tie, so Alice can't win.
    nums = [9] * 50 + [10] * 45
    rng.shuffle(nums)
    return {"nums": nums}


def random_values(rng):
    return {"nums": [rng.int(1, 99) for _ in range(100)]}


def singles_large(rng):
    # Only single-digit numbers, so Alice takes all of them and wins.
    return {"nums": [rng.int(1, 9) for _ in range(100)]}
