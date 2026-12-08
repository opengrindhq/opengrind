"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def small_steps(rng):
    nums = [rng.int(-50, 50) for _ in range(N)]
    return {"nums": nums, "lower": -300, "upper": 300}


def wide_values(rng):
    nums = [rng.int(-2147483648, 2147483647) for _ in range(N)]
    return {"nums": nums, "lower": -100000, "upper": 100000}


def zero_one(rng):
    nums = [rng.int(0, 1) for _ in range(N)]
    return {"nums": nums, "lower": 0, "upper": 1000}
