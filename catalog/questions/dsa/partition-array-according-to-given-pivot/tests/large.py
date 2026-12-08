"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_wide(rng):
    nums = [rng.int(-10**6, 10**6) for _ in range(N)]
    return {"nums": nums, "pivot": nums[rng.int(0, N - 1)]}


def small_range(rng):
    # Only seven distinct values, so the equal group is huge and copies of the pivot sit everywhere.
    nums = [rng.int(-3, 3) for _ in range(N)]
    return {"nums": nums, "pivot": nums[rng.int(0, N - 1)]}


def limit_values(rng):
    # Values sit only at the two limits and at zero.
    edges = [-10**6, 0, 10**6]
    nums = [edges[rng.int(0, 2)] for _ in range(N)]
    return {"nums": nums, "pivot": nums[rng.int(0, N - 1)]}
