"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name."""

# Fifty rows and up to fifty columns, with values up to 2500, as the statement allows.


def random_square(rng):
    return {"grid": [[rng.int(1, 2500) for _ in range(50)] for _ in range(50)]}


def random_odd_width(rng):
    # An odd number of columns, so a skip that restarts each row lands on the wrong cells.
    return {"grid": [[rng.int(1, 2500) for _ in range(49)] for _ in range(50)]}


def top_square(rng):
    return {"grid": [[2500] * 50 for _ in range(50)]}
