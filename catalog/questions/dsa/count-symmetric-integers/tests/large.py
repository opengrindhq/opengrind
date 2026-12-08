"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

def random_range(rng):
    lo = rng.int(1, 5000)
    hi = rng.int(lo, 10000)
    return {"low": lo, "high": hi}


def dense_four_digit(rng):
    lo = rng.int(1000, 3000)
    hi = rng.int(7000, 10000)
    return {"low": lo, "high": hi}
