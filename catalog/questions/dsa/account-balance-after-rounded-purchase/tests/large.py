"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name."""

# The price only runs from 0 to 100, so the two large tests sit at the two ends of that range.


def top_price(rng):
    return {"purchase_amount": 100}


def free_item(rng):
    return {"purchase_amount": 0}
