"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here.
Every product stays inside 32 bits: only a few values have size 2, and the rest are -1, 0 or 1."""

N = 20_000


def signs_and_twos(rng):
    nums = [rng.int(-1, 1) for _ in range(N)]
    for i in rng.sample(range(N), 25):
        nums[i] = 2 if rng.int(0, 1) == 0 else -2
    return {"nums": nums}


def ones_and_minus_ones(rng):
    nums = [rng.int(0, 1) * 2 - 1 for _ in range(N)]
    for i in rng.sample(range(N), 10):
        nums[i] = 0
    return {"nums": nums}


def all_ones(rng):
    return {"nums": [1] * N}
