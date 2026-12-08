"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def full_block(rng):
    # Every value from 1 to 1000 is listed, so the missing numbers all lie above the list.
    return {"arr": list(range(1, 1001)), "k": 1000}


def sparse_random(rng):
    picked = sorted(rng.sample(list(range(1, 1001)), 300))
    return {"arr": picked, "k": rng.int(1, 1000)}


def dense_random(rng):
    picked = sorted(rng.sample(list(range(1, 1001)), 990))
    return {"arr": picked, "k": rng.int(1, 1000)}
