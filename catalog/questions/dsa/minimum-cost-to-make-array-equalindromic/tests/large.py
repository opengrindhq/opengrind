"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100000
TOP = 10**9


def random_large(rng):
    # Values spread across the whole allowed range.
    return {"nums": [rng.int(1, TOP) for _ in range(N)]}


def half_and_half(rng):
    # Half the values at 1 and half at the limit: every choice in between costs the same.
    nums = [1] * (N // 2) + [TOP] * (N // 2)
    rng.shuffle(nums)
    return {"nums": nums}


def all_top(rng):
    # Every value at the limit, where the best palindrome is the one just below it.
    return {"nums": [TOP] * N}
