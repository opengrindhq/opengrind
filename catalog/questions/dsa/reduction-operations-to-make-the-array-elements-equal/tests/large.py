"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 50_000


def random_values(rng):
    # Fifty thousand values spread across the whole range.
    return {"nums": [rng.int(1, N) for _ in range(N)]}


def shuffled_run(rng):
    # Every value from 1 to n exactly once, in a shuffled order: no repeats at all.
    nums = list(range(1, N + 1))
    rng.shuffle(nums)
    return {"nums": nums}


def few_values(rng):
    # Only ten distinct values, so each value repeats thousands of times.
    return {"nums": [rng.int(1, 10) for _ in range(N)]}
