# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.


def random_row(rng):
    prices = [rng.int(1, 1_000_000_000) for _ in range(100_000)]
    budgets = [rng.int(0, 1_000_000_000) for _ in range(100_000)]
    return {"prices": prices, "budgets": budgets}


def full_row(rng):
    # Every price and every budget at the limit: all customers buy, all at the largest price.
    return {"prices": [1_000_000_000] * 100_000, "budgets": [1_000_000_000] * 100_000}


def sparse_row(rng):
    # Distinct prices 1 to 100,000 in random order; budgets are small, so later customers find nothing.
    prices = list(range(1, 100_001))
    rng.shuffle(prices)
    budgets = [rng.int(0, 100_000) for _ in range(100_000)]
    return {"prices": prices, "budgets": budgets}
