"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_box(rng):
    # Sides and mass drawn across their whole allowed ranges.
    return {
        "length": rng.int(1, 100_000),
        "width": rng.int(1, 100_000),
        "height": rng.int(1, 100_000),
        "mass": rng.int(1, 1000),
    }


def random_small(rng):
    # Small boxes, where neither rule is close to triggering, so the mass decides most answers.
    return {
        "length": rng.int(1, 100),
        "width": rng.int(1, 100),
        "height": rng.int(1, 100),
        "mass": rng.int(1, 1000),
    }


def wrap_zone(rng):
    # Sides near two thousand, so the volume sits just past four billion, beyond a 32-bit integer.
    return {
        "length": rng.int(1900, 2100),
        "width": rng.int(1900, 2100),
        "height": rng.int(900, 1100),
        "mass": rng.int(1, 1000),
    }
