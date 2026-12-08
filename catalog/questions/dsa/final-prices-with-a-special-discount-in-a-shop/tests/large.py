"""Generators for the large tests. Each takes the harness's seeded rng (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 500


def random_prices(rng):
    return {"prices": [rng.int(1, 1000) for _ in range(N)]}


def falling_prices(rng):
    # Every price is 2 below the one before it, from 1000 down to 2: each item's discount is the next item.
    return {"prices": [1000 - 2 * i for i in range(N)]}


def small_range(rng):
    # Prices from 1 to 20 only, so equal prices and long runs of discounts are common.
    return {"prices": [rng.int(1, 20) for _ in range(N)]}
