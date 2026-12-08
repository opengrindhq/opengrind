"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_top(rng):
    # Numbers near the top of the range, where the replacement chain is longest.
    return {"n": rng.int(90_000, 100_000)}
