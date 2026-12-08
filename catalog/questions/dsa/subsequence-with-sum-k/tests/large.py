"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 20


def full_hundreds(rng):
    # Every number is at the value limit, and k is the largest sum of all of them.
    return {"nums": [100] * N, "k": 2000}


def random_pick(rng):
    # The target is the sum of a random group, so the answer is yes.
    nums = [rng.int(1, 100) for _ in range(N)]
    k = sum(rng.sample(nums, 7))
    return {"nums": nums, "k": k}


def even_vs_odd(rng):
    # Every number is even and the target is odd, so no group can reach it.
    nums = [2 * rng.int(1, 50) for _ in range(N)]
    return {"nums": nums, "k": 2 * rng.int(1, 999) + 1}
