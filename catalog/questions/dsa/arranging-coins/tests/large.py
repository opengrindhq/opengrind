"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

MAX_N = 2_147_483_647


def random_coins(rng):
    return {"n": rng.int(1, MAX_N)}


def random_huge(rng):
    return {"n": rng.int(2_000_000_000, MAX_N)}


def random_big(rng):
    return {"n": rng.int(100_000_000, 1_000_000_000)}
