"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_walk(rng):
    price, prices = 5000, []
    for _ in range(20000):
        price = min(10000, max(0, price + rng.int(-60, 60)))
        prices.append(price)
    return {"prices": prices}


def never_rises(rng):
    # One-digit prices keep 32,000 values under 100 KB of JSON.
    return {"prices": [9 - day // 3200 for day in range(32000)]}


def extremes_misplaced(rng):
    n = 20000
    prices = [rng.int(3000, 6000) for _ in range(n)]
    prices[0] = 10000
    prices[n // 3] = 1000
    prices[2 * n // 3] = 9500
    prices[n - 2] = 0
    prices[n - 1] = 500
    return {"prices": prices}
