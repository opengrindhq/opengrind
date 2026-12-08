"""Generators for the large tests, at the constraint limit of 30 rows. Each takes the harness's seeded `rng` and
returns the arguments by name. The expected answers are computed by the build."""


def max_rows(rng):
    # The largest allowed input.
    return {"num_rows": 30}


def random_rows(rng):
    # Anywhere from 21 to 28 rows, away from the sizes the other tests use.
    return {"num_rows": rng.int(21, 28)}
