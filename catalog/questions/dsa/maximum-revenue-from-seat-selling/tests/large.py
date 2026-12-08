"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""


def random_rows(rng):
    return {"vacant_seats": [rng.int(0, 10_000) for _ in range(100_000)], "fans": 100_000}


def full_rows(rng):
    # Every row at the limit: the largest possible answer, 100,000 × 10,000.
    return {"vacant_seats": [10_000] * 100_000, "fans": 100_000}


def two_full_rows(rng):
    # Two rows, more fans than seats in either row alone.
    return {"vacant_seats": [10_000, 10_000], "fans": 20_000}
