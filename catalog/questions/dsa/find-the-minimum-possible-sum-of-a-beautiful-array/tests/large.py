"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def max_both(rng):
    # The largest count and the largest target together.
    return {"n": 1_000_000_000, "target": 1_000_000_000}


def max_target_one(rng):
    # The largest count with a target of 1: every entry comes from the block starting at the target.
    return {"n": 1_000_000_000, "target": 1}


def random_pair(rng):
    return {"n": rng.int(1, 1_000_000_000), "target": rng.int(1, 1_000_000_000)}
