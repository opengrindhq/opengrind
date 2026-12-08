"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 1000


def many_types(rng):
    return {
        "box_types": [[rng.int(1, 1000), rng.int(1, 1000)] for _ in range(N)],
        "truck_size": rng.int(1, 10**6),
    }


def equal_ratio(rng):
    # Every type is 1,000 boxes of 1,000 units; the truck takes all but one box of the largest possible load.
    return {"box_types": [[1000, 1000] for _ in range(N)], "truck_size": 10**6 - 1}


def ramp_units(rng):
    # Type i holds i + 1 units per box, 1,000 boxes each, in increasing order of units.
    return {"box_types": [[1000, i + 1] for i in range(N)], "truck_size": 500000}
