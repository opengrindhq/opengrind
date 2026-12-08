"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 500
STEP = 2_000_000
TARGET = 1_000_000_000


def positions(rng):
    # 500 stations, strictly increasing and all below the target. Station i sits inside its own block of
    # 2,000,000 miles, so no two stations share a position.
    return [STEP * i + rng.int(1, STEP - 1) for i in range(N)]


def random_road(rng):
    # Each station holds 1 to 4 million liters, and the car starts with 1 to 3 million.
    return {
        "target": TARGET,
        "start_fuel": rng.int(1, 3_000_000),
        "stations": [[p, rng.int(1, 4_000_000)] for p in positions(rng)],
    }


def heavy_fuel(rng):
    # Each station holds almost a billion liters, so the distance the car can reach passes the 32-bit range.
    return {
        "target": TARGET,
        "start_fuel": rng.int(1, 3_000_000),
        "stations": [[p, rng.int(900_000_000, 999_999_999)] for p in positions(rng)],
    }


def tight_road(rng):
    # Each station holds 1 to 2 million liters, less than the gap to the next station on average,
    # so the car runs short and needs many stops, or cannot get there at all.
    return {
        "target": TARGET,
        "start_fuel": rng.int(2_000_000, 4_000_000),
        "stations": [[p, rng.int(1, 2_000_000)] for p in positions(rng)],
    }
