"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_values(rng):
    nums = [rng.int(1, 100_000) for _ in range(N)]
    return {"nums": nums, "k": rng.int(1, 100_000)}


def shuffled_spread(rng):
    # Every value from 1 to 100,000 exactly once, in a shuffled order, with the largest budget.
    nums = list(range(1, N + 1))
    rng.shuffle(nums)
    return {"nums": nums, "k": 100_000}


def half_and_half(rng):
    # Half the array is 1 and half is 100,000. Lifting even one 1 costs about 10^5 steps per element.
    nums = [1] * (N // 2) + [100_000] * (N // 2)
    rng.shuffle(nums)
    return {"nums": nums, "k": 100_000}
