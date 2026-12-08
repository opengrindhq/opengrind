"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def large_gold(rng):
    # Many 75-value coins, near the limit, with a full silver supply.
    return {"x": rng.int(90, 100), "y": rng.int(90, 99)}


def large_silver(rng):
    # Full silver supply, a middling gold count.
    return {"x": rng.int(60, 89), "y": 100}


def random_pair(rng):
    return {"x": rng.int(1, 100), "y": rng.int(1, 100)}
