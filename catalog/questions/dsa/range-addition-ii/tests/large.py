"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

def large_ops(rng):
    ops = [[rng.int(1, 40000), rng.int(1, 40000)] for _ in range(10000)]
    return {"m": 40000, "n": 40000, "ops": ops}


def large_corner(rng):
    ops = [[rng.int(1, 50), rng.int(1, 50)] for _ in range(10000)]
    return {"m": 40000, "n": 40000, "ops": ops}
