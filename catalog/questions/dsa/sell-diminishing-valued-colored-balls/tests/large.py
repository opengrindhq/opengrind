"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by parameter name. Expected outputs are computed by the build, never written here."""


def random_stock(rng):
    inventory = [rng.int(1, 1000000000) for _ in range(100000)]
    return {"inventory": inventory, "orders": rng.int(1, 1000000000)}


def full_sale(rng):
    return {"inventory": [1000000000] * 100000, "orders": 1000000000}


def small_counts(rng):
    inventory = [rng.int(1, 10) for _ in range(100000)]
    return {"inventory": inventory, "orders": rng.int(1, sum(inventory))}
