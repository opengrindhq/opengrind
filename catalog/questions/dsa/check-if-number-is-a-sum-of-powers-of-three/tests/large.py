"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_n(rng):
    # Any whole number up to the limit: the answer is spread over both yes and no.
    return {"n": rng.int(1, 10_000_000)}
