"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_pattern(rng):
    # Eight letters at the limit, each one picked at random.
    return {"pattern": "".join("ID"[rng.int(0, 1)] for _ in range(8))}
