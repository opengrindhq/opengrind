# Generator for the large test. Takes the harness's seeded rng and returns the arguments by name.


def max_rows(rng):
    # The largest allowed n: 50 rows, the last one holding 50 stars.
    return {"n": 50}
