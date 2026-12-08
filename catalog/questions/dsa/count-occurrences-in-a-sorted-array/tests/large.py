"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 200_000


def random_sorted(rng):
    # Values from a small range, so many repeat and the target often has a long run.
    return {"arr": sorted(rng.int(1, 1_000) for _ in range(N)), "target": rng.int(1, 1_000)}


def one_value(rng):
    # Every element is the target at the top of the value range.
    return {"arr": [1_000_000] * N, "target": 1_000_000}


def spread(rng):
    # Distinct, climbing values with no repeats: the target sits once, in the middle.
    return {"arr": [i * 5 + 1 for i in range(N)], "target": 500_001}
