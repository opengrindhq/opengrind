# Generators for the large tests. Each takes the seeded rng and returns the arguments by name.

N = 99_999


def random_budget(rng):
    lows = [rng.int(1, 1000) for _ in range(N)]
    highs = [x + rng.int(0, 1000) for x in lows]
    budget = rng.int(sum(lows), 100_000_000)
    return {"lows": lows, "highs": highs, "budget": budget}


def tight_budget(rng):
    lows = [rng.int(1, 1000) for _ in range(N)]
    highs = [rng.int(x, 100_000) for x in lows]
    budget = sum(lows) + rng.int(0, 2000)
    return {"lows": lows, "highs": highs, "budget": budget}


def full_range(rng):
    # Every student can take anything from 1 to 100,000, with a large budget.
    return {"lows": [1] * N, "highs": [100_000] * N, "budget": 100_000_000}
