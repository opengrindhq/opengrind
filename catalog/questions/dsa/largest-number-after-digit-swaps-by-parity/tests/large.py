"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def top_value(rng):
    # The largest allowed value: ten digits, the only one of its size.
    return {"num": 1_000_000_000}


def random_value(rng):
    # Any value the statement allows, drawn at random.
    return {"num": rng.int(1, 1_000_000_000)}
