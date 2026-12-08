"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 1000
MAX_RIGHT = N * (N + 1) // 2


def all_hundreds(rng):
    # Every element at the value limit, the whole range: the true total is far past the modulus.
    return {"nums": [100] * N, "n": N, "left": 1, "right": MAX_RIGHT}


def random_values(rng):
    # Random elements and a random window somewhere in the middle of the sorted sums.
    nums = [rng.int(1, 100) for _ in range(N)]
    left = rng.int(1, MAX_RIGHT)
    right = rng.int(left, MAX_RIGHT)
    return {"nums": nums, "n": N, "left": left, "right": right}


def few_values(rng):
    # Only three distinct element values, so many subarrays share the same sum.
    nums = [rng.int(1, 3) for _ in range(N)]
    left = rng.int(1, MAX_RIGHT)
    right = rng.int(left, MAX_RIGHT)
    return {"nums": nums, "n": N, "left": left, "right": right}
