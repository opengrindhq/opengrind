"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_full(rng):
    return {
        "base_costs": [rng.int(1, 10_000) for _ in range(10)],
        "topping_costs": [rng.int(1, 10_000) for _ in range(10)],
        "target": rng.int(1, 10_000),
    }


def max_prices(rng):
    # Every base is the cheapest possible, and every topping is almost the top price.
    return {"base_costs": [1] * 10, "topping_costs": [9_999] * 10, "target": 10_000}


def many_ties(rng):
    # Every total is even and the target is odd, so most of the closest totals come in tied pairs.
    return {"base_costs": [2 * i for i in range(1, 11)], "topping_costs": [2] * 10, "target": 37}
