"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

COUNT = 1000
TOP_PRICE = 100_000


def random_prices(rng):
    return {"prices": [rng.int(1, TOP_PRICE) for _ in range(COUNT)]}


def all_top(rng):
    # Every fruit at the top price: the answer is one price for each purchase in the cheapest chain.
    return {"prices": [TOP_PRICE] * COUNT}
