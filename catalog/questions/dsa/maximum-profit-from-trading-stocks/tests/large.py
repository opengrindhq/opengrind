N = 100


def random_stocks(rng):
    present = [rng.int(1, 1000) for _ in range(N)]
    future = [rng.int(1, 2000) for _ in range(N)]
    return {"present": present, "future": future, "budget": rng.int(0, 1000)}


def all_gain_stocks(rng):
    # Every stock is worth more next year, and the budget is at its limit.
    present = [rng.int(1, 1000) for _ in range(N)]
    future = [p + rng.int(1, 1000) for p in present]
    return {"present": present, "future": future, "budget": 1000}


def tight_budget_stocks(rng):
    # Expensive stocks and a budget that only fits a few of them.
    present = [rng.int(500, 1000) for _ in range(N)]
    future = [rng.int(1, 2000) for _ in range(N)]
    return {"present": present, "future": future, "budget": rng.int(900, 1000)}
