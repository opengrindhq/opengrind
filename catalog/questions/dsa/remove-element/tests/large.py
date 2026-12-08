"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_list(rng):
    return {"nums": [rng.int(0, 50) for _ in range(100)], "val": rng.int(0, 50)}


def all_val(rng):
    return {"nums": [50] * 100, "val": 50}


def alternating(rng):
    return {"nums": [50 if i % 2 == 0 else 0 for i in range(100)], "val": 50}
