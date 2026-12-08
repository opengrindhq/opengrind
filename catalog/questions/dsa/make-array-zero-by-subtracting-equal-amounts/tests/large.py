"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

def all_distinct_generator(rng):
    return {"nums": list(range(1, 101))}


def random_with_zeros(rng):
    return {"nums": [rng.int(0, 100) for _ in range(100)]}


def few_unique_values(rng):
    vals = [0, 15, 42, 88]
    return {"nums": [vals[rng.int(0, 3)] for _ in range(100)]}
