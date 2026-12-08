"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name."""

N = 100_000


def random_levels(rng):
    nums = [rng.int(1, 10**6) for _ in range(N)]
    return {"nums": nums, "cost1": rng.int(1, 10**6), "cost2": rng.int(1, 10**6)}


def one_low_rest_high(rng):
    return {"nums": [1] + [10**6] * (N - 1), "cost1": 10**6, "cost2": 1}


def rising_by_ten(rng):
    return {"nums": [1 + 10 * i for i in range(N)], "cost1": 1000, "cost2": 1500}
