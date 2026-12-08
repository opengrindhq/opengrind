"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_walk(rng):
    # Steps of minus one, zero or plus one, kept inside the price limits.
    price = 50_000
    prices = []
    for _ in range(N):
        prices.append(price)
        price = min(100_000, max(1, price + rng.int(-1, 1)))
    return {"prices": prices}


def full_descent(rng):
    # Every day is exactly one below the day before.
    return {"prices": [100_000 - i for i in range(N)]}


def sawtooth_blocks(rng):
    # Descents of fifty days, each starting from the top of the range.
    return {"prices": [100_000 - (i % 50) for i in range(N)]}
