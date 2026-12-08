"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 1000


def random_row(rng):
    nums = [rng.int(1, 10000) for _ in range(N)]
    return {"nums": nums, "target": nums[rng.int(0, N - 1)], "start": rng.int(0, N - 1)}


def small_values(rng):
    nums = [rng.int(1, 5) for _ in range(N)]
    nums[rng.int(0, N - 1)] = 3
    return {"nums": nums, "target": 3, "start": rng.int(0, N - 1)}


def big_gap(rng):
    return {"nums": [1] * (N - 1) + [7], "target": 7, "start": 0}
