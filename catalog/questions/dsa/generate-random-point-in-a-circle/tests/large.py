"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def medium_disc(rng):
    # 600 calls on one disc: enough for the spread of the points to tell an even spread from a bunched one.
    radius = rng.int(20, 60) / 10
    return {"calls": ["Solution"] + ["rand_point"] * 600, "inputs": [[radius, -1.0, 4.0]] + [[]] * 600}


def large_disc(rng):
    # 3,000 calls on a wide disc whose centre is far from the origin.
    radius = float(rng.int(1000, 5_000_000))
    return {"calls": ["Solution"] + ["rand_point"] * 3000, "inputs": [[radius, -3_000_000.0, 7_500_000.0]] + [[]] * 3000}
