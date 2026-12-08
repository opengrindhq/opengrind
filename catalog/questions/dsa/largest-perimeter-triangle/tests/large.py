"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_sides(rng):
    return {"nums": [rng.int(1, 1_000_000) for _ in range(10_000)]}


def all_at_limit(rng):
    # Every side at the limit: any three of them form a triangle, so the answer is the largest sum.
    return {"nums": [1_000_000] * 10_000}
