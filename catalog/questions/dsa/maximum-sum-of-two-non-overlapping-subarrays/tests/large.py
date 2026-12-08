"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 1000


def random_nums(rng):
    return {"nums": [rng.int(0, 1000) for _ in range(N)], "first_len": 300, "second_len": 400}


def ramp(rng):
    return {"nums": list(range(N)), "first_len": 500, "second_len": 500}


def spikes(rng):
    nums = [0] * N
    nums[0] = 1000
    nums[-1] = 1000
    return {"nums": nums, "first_len": 2, "second_len": 3}
