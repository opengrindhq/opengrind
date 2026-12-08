"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""

N = 3000


def random_budget(rng):
    return {"prices": [rng.int(1, 10**9) for _ in range(N)], "amount": rng.int(1, 10**9)}


def small_prices(rng):
    # Cheap days, so the budget runs out partway down the list.
    return {"prices": [rng.int(1, 1000) for _ in range(N)], "amount": 10**9}


def max_budget(rng):
    # Prices spread up to the limit, and the budget at its limit too.
    return {"prices": [rng.int(1, 10**9) for _ in range(N)], "amount": 10**9}
