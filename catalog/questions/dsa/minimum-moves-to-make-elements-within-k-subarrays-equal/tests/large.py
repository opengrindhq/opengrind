"""Generators for the random and large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and
returns the arguments by name. Expected outputs are computed by the build, never written here."""

LIMIT = 10**6
N = 100_000


def small_array(rng):
    n = rng.int(2, 9)
    x = rng.int(2, n)
    k = rng.int(1, n // x)
    return {"nums": [rng.int(-6, 6) for _ in range(n)], "x": x, "k": k}


def big_pairs(rng):
    # Random values across the full range, with blocks of two: many pairs to compare.
    return {"nums": [rng.int(-LIMIT, LIMIT) for _ in range(N)], "x": 2, "k": 15}


def big_windows(rng):
    # Random values with blocks of 1000, so every window needs a real median search.
    return {"nums": [rng.int(-LIMIT, LIMIT) for _ in range(N)], "x": 1000, "k": 15}


def big_halves(rng):
    # Mostly small values with rare extreme ones, and two blocks that together cover half the array each.
    nums = []
    for _ in range(N):
        if rng.int(0, 99) == 0:
            nums.append(LIMIT if rng.int(0, 1) == 0 else -LIMIT)
        else:
            nums.append(rng.int(-5, 5))
    return {"nums": nums, "x": 50_000, "k": 2}
