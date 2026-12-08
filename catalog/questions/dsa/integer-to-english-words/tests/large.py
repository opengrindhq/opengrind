"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

LIMIT = 2_147_483_647


def near_max(rng):
    # Numbers close to the top of the range: every scale word is in use.
    return {"num": rng.int(2_000_000_000, LIMIT)}


def random_any(rng):
    return {"num": rng.int(0, LIMIT)}


def random_mid(rng):
    return {"num": rng.int(1_000, 999_999_999)}
