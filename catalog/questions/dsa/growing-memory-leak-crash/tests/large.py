"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_pair(rng):
    return {"memory1": rng.int(0, 2_147_483_647), "memory2": rng.int(0, 2_147_483_647)}


def near_limit_pair(rng):
    return {"memory1": rng.int(2_000_000_000, 2_147_483_647), "memory2": rng.int(2_000_000_000, 2_147_483_647)}


def mid_pair(rng):
    return {"memory1": rng.int(0, 100_000), "memory2": rng.int(0, 100_000)}
