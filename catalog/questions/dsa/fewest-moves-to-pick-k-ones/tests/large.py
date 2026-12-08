"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_row(rng):
    n = 100000
    nums = [rng.int(0, 1) for _ in range(n)]
    changes = rng.int(0, 100000)
    k = rng.int(1, min(100000, sum(nums) + changes))
    return {"nums": nums, "k": k, "max_changes": changes}


def sparse_ones(rng):
    n = 100000
    nums = [1 if rng.int(0, 999) == 0 else 0 for _ in range(n)]
    changes = rng.int(0, 60)
    k = rng.int(1, min(100000, sum(nums) + changes))
    return {"nums": nums, "k": k, "max_changes": changes}


def cap_limits(rng):
    n = 100000
    nums = [rng.int(0, 1) for _ in range(n)]
    return {"nums": nums, "k": 100000, "max_changes": 100000}
