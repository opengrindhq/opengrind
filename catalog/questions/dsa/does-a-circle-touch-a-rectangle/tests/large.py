"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_case(rng):
    x1 = rng.int(-10000, 9999)
    y1 = rng.int(-10000, 9999)
    return {
        "radius": rng.int(1, 2000),
        "x_center": rng.int(-10000, 10000),
        "y_center": rng.int(-10000, 10000),
        "x1": x1,
        "y1": y1,
        "x2": rng.int(x1 + 1, 10000),
        "y2": rng.int(y1 + 1, 10000),
    }


def near_centre(rng):
    # Thin rectangles, most of them far from the circle.
    x1 = rng.int(-10000, 9990)
    y1 = rng.int(-10000, 9990)
    return {
        "radius": rng.int(1, 2000),
        "x_center": rng.int(-10000, 10000),
        "y_center": rng.int(-10000, 10000),
        "x1": x1,
        "y1": y1,
        "x2": rng.int(x1 + 1, x1 + 10),
        "y2": rng.int(y1 + 1, y1 + 10),
    }


def limit_case(rng):
    # The biggest radius, with rectangles that start at the lowest coordinate limit.
    return {
        "radius": 2000,
        "x_center": rng.int(-10000, 10000),
        "y_center": rng.int(-10000, 10000),
        "x1": -10000,
        "y1": -10000,
        "x2": rng.int(-9999, 10000),
        "y2": rng.int(-9999, 10000),
    }
