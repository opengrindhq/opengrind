"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

DAYS = 1000


def alternating_days(rng):
    # The price swings between the limits every day: the most trades the limit allows, each worth 1,000.
    return {"k": 100, "prices": [0 if i % 2 == 0 else 1000 for i in range(DAYS)]}


def random_days(rng):
    return {"k": rng.int(1, 100), "prices": [rng.int(0, 1000) for _ in range(DAYS)]}


def extreme_days(rng):
    # Every price is either the floor or the ceiling, with the limit close to its maximum.
    return {"k": rng.int(90, 100), "prices": [rng.int(0, 1) * 1000 for _ in range(DAYS)]}
