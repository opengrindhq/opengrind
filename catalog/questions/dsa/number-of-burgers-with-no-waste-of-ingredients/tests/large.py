"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def mixed_recipe(rng):
    # Cheese between 3 and 5 million, and an even tomato count from twice the cheese up to the limit.
    cheese = rng.int(3_000_000, 5_000_000)
    tomatoes = 2 * cheese + 2 * rng.int(0, (10_000_000 - 2 * cheese) // 2)
    return {"tomato_slices": tomatoes, "cheese_slices": cheese}


def random_pair(rng):
    # Both counts anywhere up to the limit: most pairs have no answer at all.
    return {"tomato_slices": rng.int(0, 10_000_000), "cheese_slices": rng.int(0, 10_000_000)}


def jumbo_limit(rng):
    # The largest tomato count with exactly four tomatoes per cheese slice: every burger is a jumbo one.
    return {"tomato_slices": 10_000_000, "cheese_slices": 2_500_000}
