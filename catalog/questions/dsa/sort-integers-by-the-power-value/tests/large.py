"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def wide_range(rng):
    lo = rng.int(1, 100)
    hi = 1000
    return {"lo": lo, "hi": hi, "k": rng.int(1, hi - lo + 1)}


def upper_range(rng):
    lo = rng.int(400, 600)
    hi = rng.int(900, 1000)
    return {"lo": lo, "hi": hi, "k": rng.int(1, hi - lo + 1)}


def top_range(rng):
    lo = rng.int(990, 1000)
    hi = 1000
    return {"lo": lo, "hi": hi, "k": rng.int(1, hi - lo + 1)}
