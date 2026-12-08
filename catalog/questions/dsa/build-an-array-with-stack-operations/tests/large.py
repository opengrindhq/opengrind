"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def full_stream(rng):
    # The target is every number from 1 to 100, so the stack only ever grows and reading stops at n.
    return {"target": list(range(1, 101)), "n": 100}


def random_sparse(rng):
    # Thirty values picked from 1 to 100, in order. The last one is often below 100, so reading stops early.
    return {"target": sorted(rng.sample(range(1, 101), 30)), "n": 100}


def random_mid(rng):
    # Twenty values picked from 1 to 60.
    return {"target": sorted(rng.sample(range(1, 61), 20)), "n": 60}
