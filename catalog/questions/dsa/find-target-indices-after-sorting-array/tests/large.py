"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100


def random_values(rng):
    return {"nums": [rng.int(1, 100) for _ in range(N)], "target": rng.int(1, 100)}


def permuted(rng):
    # Every value from 1 to 100 exactly once, shuffled. Sorted, the 50 sits at position 49.
    nums = list(range(1, N + 1))
    rng.shuffle(nums)
    return {"nums": nums, "target": 50}


def heavy_duplicates(rng):
    # Only three distinct values, so many positions share the target.
    return {"nums": [rng.int(1, 3) for _ in range(N)], "target": 2}


def absent(rng):
    # Values stop at 50, so a target of 99 never appears.
    return {"nums": [rng.int(1, 50) for _ in range(N)], "target": 99}
