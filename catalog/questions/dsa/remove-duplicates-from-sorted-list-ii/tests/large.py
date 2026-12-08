"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def distinct_values(rng):
    # 201 different values at the limit of the value range, already in ascending order.
    return {"head": sorted(rng.sample(range(-100, 101), 201))}


def values_with_runs(rng):
    # 300 nodes, the most allowed, with short runs of equal values in random places.
    values = []
    while len(values) < 300:
        values.extend([rng.int(-100, 100)] * rng.int(1, 3))
    return {"head": sorted(values[:300])}
