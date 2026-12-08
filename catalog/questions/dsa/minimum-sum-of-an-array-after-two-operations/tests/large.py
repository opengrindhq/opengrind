"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def small_array(rng):
    # A short list of small values, with limits that are sometimes tight and sometimes loose.
    n = rng.int(1, 8)
    nums = [rng.int(0, 30) for _ in range(n)]
    return {"nums": nums, "k": rng.int(0, 30), "op1": rng.int(0, n), "op2": rng.int(0, n)}


def large_random_array(rng):
    # The full size with values across the range, and limits that are both large.
    nums = [rng.int(0, 100_000) for _ in range(100)]
    return {"nums": nums, "k": rng.int(0, 100_000), "op1": 100, "op2": rng.int(60, 100)}


def large_limit_array(rng):
    # Every value at the top of the range and k at its smallest useful size, so both operations always apply.
    nums = [100_000 - rng.int(0, 5) for _ in range(100)]
    return {"nums": nums, "k": 1, "op1": 100, "op2": 100}
