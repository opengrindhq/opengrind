"""Generators for the generated tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 5000


def small_random(rng):
    nums = [rng.int(1, 4) for _ in range(rng.int(1, 7))]
    return {"nums": nums, "k": rng.int(0, min(3, len(nums)))}


def long_runs_k0(rng):
    # With no switches allowed, the answer is the longest run of one value.
    return {"nums": [rng.int(1, 3) for _ in range(N)], "k": 0}


def long_small_values(rng):
    # Few distinct values and the full budget of switches: long answers with many repeats.
    return {"nums": [rng.int(1, 20) for _ in range(N)], "k": 50}


def long_wide_values(rng):
    # Values spread over the whole range, with the extremes at the start: almost every value is new.
    nums = [rng.int(1, 10**9) for _ in range(N)]
    nums[0] = 1
    nums[1] = 10**9
    return {"nums": nums, "k": 50}


def long_runs(rng):
    # Blocks of one value, each up to thirty long: the switches have to be spent with care.
    nums = []
    while len(nums) < N:
        value = rng.int(1, 1000)
        nums += [value] * rng.int(1, 30)
    return {"nums": nums[:N], "k": 25}
