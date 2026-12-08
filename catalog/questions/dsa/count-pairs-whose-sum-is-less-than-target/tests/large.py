"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def all_min(rng):
    # Fifty copies of the smallest value against the largest target: every pair counts, 1,225 in all.
    return {"nums": [-50] * 50, "target": 50}


def random_fifty(rng):
    # Fifty random values and a random target, all inside the limits.
    return {"nums": [rng.int(-50, 50) for _ in range(50)], "target": rng.int(-50, 50)}
