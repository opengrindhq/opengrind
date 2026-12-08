"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_nums(rng):
    # Distinct values spread over the whole range, with a random threshold.
    nums = rng.sample(range(1, 1_000_000_001), N)
    return {"nums": nums, "x": rng.int(0, N - 1)}


def zero_gap(rng):
    # Threshold 0: any two different positions may pair.
    nums = rng.sample(range(1, 1_000_000_001), N)
    return {"nums": nums, "x": 0}


def ascending_spread(rng):
    # Rising values with a fixed gap between them, and a threshold of half the length.
    return {"nums": [i * 9_000 + 1 for i in range(N)], "x": N // 2}


def few_values(rng):
    # Only three distinct values, so the closest pair is often a repeat.
    return {"nums": [rng.int(1, 3) for _ in range(N)], "x": rng.int(1, N - 1)}
