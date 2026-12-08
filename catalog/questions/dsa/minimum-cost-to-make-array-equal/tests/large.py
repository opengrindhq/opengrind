"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_wide(rng):
    # Values spread over the whole range; prices up to 1,000 keep the answer below 2^53.
    nums = [rng.int(1, 10**6) for _ in range(N)]
    cost = [rng.int(1, 1000) for _ in range(N)]
    return {"nums": nums, "cost": cost}


def rising_line(rng):
    # Values climb one by one at equal price, so the answer is about 2.5 * 10^15 and needs
    # 64-bit arithmetic.
    return {"nums": [i + 1 for i in range(N)], "cost": [10**6] * N}


def tight_cluster(rng):
    # Values and prices sit near the top of their range. The answer is large, but far below 2^53.
    nums = [rng.int(999_990, 10**6) for _ in range(N)]
    cost = [rng.int(900_000, 10**6) for _ in range(N)]
    return {"nums": nums, "cost": cost}
