"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_split_1e6(rng):
    return {"n": rng.int(500000, 1000000), "limit": rng.int(1, 1000000)}


def near_third_1e6(rng):
    # The cap sits just above a third of the candies, so almost every split is close to the limit.
    n = rng.int(900000, 1000000)
    return {"n": n, "limit": n // 3 + rng.int(0, 5)}


def small_cap_1e6(rng):
    # A cap well below a third of the candies: many inputs have no valid split at all.
    return {"n": rng.int(600000, 1000000), "limit": rng.int(1, 300000)}
