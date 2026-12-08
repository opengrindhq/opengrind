"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_range(rng):
    # A range that may be as wide as the whole limit.
    l = rng.int(1, 999999998)
    r = rng.int(l, 999999999)
    return {"l": l, "r": r}


def narrow_range(rng):
    # A short range near the top of the limit, where the bound has many digits.
    base = rng.int(1, 999999000)
    return {"l": base, "r": base + rng.int(0, 999)}
