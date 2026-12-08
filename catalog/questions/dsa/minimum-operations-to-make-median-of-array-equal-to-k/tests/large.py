"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 200_000


def random_values(rng):
    return {"nums": [rng.int(1, 1_000_000_000) for _ in range(N)], "k": rng.int(1, 1_000_000_000)}


def all_max(rng):
    return {"nums": [1_000_000_000] * N, "k": 1}


def shuffled_small(rng):
    # The values 1 to 200,000, shuffled, so the median sits far below the target and the sorted order is hidden.
    nums = list(range(1, N + 1))
    rng.shuffle(nums)
    return {"nums": nums, "k": 1_000_000_000}
