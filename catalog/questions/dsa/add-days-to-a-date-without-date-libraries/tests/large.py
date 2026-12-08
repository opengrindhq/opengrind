"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""


def random_date(rng):
    return {"year": rng.int(1, 9999), "month": rng.int(1, 12), "day": rng.int(1, 28), "days": rng.int(0, 1_000_000_000)}


def late_random_date(rng):
    return {"year": rng.int(1, 9999), "month": rng.int(1, 12), "day": rng.int(1, 28), "days": rng.int(900_000_000, 1_000_000_000)}


def far_future(rng):
    return {"year": 9999, "month": 12, "day": 31, "days": 1_000_000_000}
