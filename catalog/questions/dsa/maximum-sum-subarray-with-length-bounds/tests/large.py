# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.

N = 2000


def random_profit(rng):
    profit = [rng.int(-100000, 100000) for _ in range(N)]
    low = rng.int(1, 1000)
    high = rng.int(low, N)
    return {"profit": profit, "low": low, "high": high}


def negative_profit(rng):
    # Every day loses money, so the answer is the least bad run.
    profit = [rng.int(-100000, -1) for _ in range(N)]
    low = rng.int(500, 1000)
    high = rng.int(1500, N)
    return {"profit": profit, "low": low, "high": high}


def full_profit(rng):
    # Every day at the top of the range: the largest possible answer, 2000 x 100000.
    return {"profit": [100000] * N, "low": 1, "high": N}
