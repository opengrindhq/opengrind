"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def near_limit(rng):
    # One of the nine numbers just below the limit. Never 100,000 itself, which is a hidden test of its own.
    return {"num": 100_000 - rng.int(1, 9)}


def random_big(rng):
    # Stays well above the small hidden tests and below the limit, so it cannot repeat one of them.
    return {"num": rng.int(50_000, 99_000)}
