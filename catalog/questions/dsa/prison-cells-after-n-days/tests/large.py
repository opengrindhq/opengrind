"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

MAX_DAYS = 1_000_000_000


def random_cells(rng):
    return [rng.int(0, 1) for _ in range(8)]


def late_day(rng):
    # A late day, well past the first hundred million.
    return {"cells": random_cells(rng), "n": rng.int(100_000_000, MAX_DAYS)}


def last_day(rng):
    # The largest number of days the question allows.
    return {"cells": random_cells(rng), "n": MAX_DAYS}


def any_day(rng):
    return {"cells": random_cells(rng), "n": rng.int(1, MAX_DAYS)}
