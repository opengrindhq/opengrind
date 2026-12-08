"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def near_limit(rng):
    return {
        "a": rng.int(900_000_000, 1_000_000_000),
        "b": rng.int(900_000_000, 1_000_000_000),
        "c": rng.int(1, 1_000_000_000),
    }


def full_range(rng):
    return {"a": rng.int(1, 1_000_000_000), "b": rng.int(1, 1_000_000_000), "c": rng.int(1, 1_000_000_000)}
