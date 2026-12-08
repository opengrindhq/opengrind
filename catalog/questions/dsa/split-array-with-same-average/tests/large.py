"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 30


def small_random(rng):
    return {"nums": [rng.int(0, 20) for _ in range(12)]}


def random_row(rng):
    nums = [rng.int(0, 9_000) for _ in range(N)]
    # Nudge the first value until the total shares no factor with 30. Then no group size gives a whole
    # target total, the answer is false, and an exhaustive search has to try every split to prove it.
    total = sum(nums)
    while total % 2 == 0 or total % 3 == 0 or total % 5 == 0:
        nums[0] += 1
        total += 1
    return {"nums": nums}


def all_max(rng):
    return {"nums": [10_000] * N}


def one_short(rng):
    # Every value is a multiple of 10,000 except one 1, so only group size 10 gives a whole target total.
    return {"nums": [10_000] * (N - 1) + [1]}
