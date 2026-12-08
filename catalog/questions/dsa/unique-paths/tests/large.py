"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

# Grids are kept so the answer stays within 2 * 10^9: a 100-long side with a short side of 6 or 7,
# or a square grid of 15 or 16 a side.


def wide_grid(rng):
    return {"m": 100, "n": rng.int(6, 7)}


def tall_grid(rng):
    return {"m": rng.int(6, 7), "n": 100}


def balanced_grid(rng):
    k = rng.int(15, 16)
    return {"m": k, "n": k}
