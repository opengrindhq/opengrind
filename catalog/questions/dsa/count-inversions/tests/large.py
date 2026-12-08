"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100000


def random_values(rng):
    return {"nums": [rng.int(-100000, 100000) for _ in range(N)]}


def descending(rng):
    return {"nums": [N - i for i in range(N)]}


def near_sorted(rng):
    nums = list(range(-50000, 50000))
    for _ in range(40):
        i = rng.int(0, N - 1)
        j = rng.int(0, N - 1)
        nums[i], nums[j] = nums[j], nums[i]
    return {"nums": nums}
