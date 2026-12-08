"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def all_ones(rng):
    # Every digit costs 1, so the longest possible answer has 5,000 digits.
    return {"cost": [1] * 9, "target": 5000}


def random_costs(rng):
    # Random digit costs across the whole range, and a random target.
    return {"cost": [rng.int(1, 5000) for _ in range(9)], "target": rng.int(1, 5000)}


def random_small_costs(rng):
    # Cheap random digit costs and the largest target, so the answer has many digits.
    return {"cost": [rng.int(1, 30) for _ in range(9)], "target": 5000}
