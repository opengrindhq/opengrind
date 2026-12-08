"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_costs(rng):
    return {"total": 1000000 - rng.int(0, 999), "cost1": rng.int(1, 3000), "cost2": rng.int(1, 3000)}


def unit_costs(rng):
    return {"total": 1000000, "cost1": 1, "cost2": 1}


def big_pen(rng):
    return {"total": 1000000, "cost1": rng.int(500000, 1000000), "cost2": rng.int(1, 1000)}
