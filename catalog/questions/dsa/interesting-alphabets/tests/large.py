"""Generator for the large test. Takes the harness's seeded rng and returns the arguments by name."""


def max_rows(rng):
    # The largest allowed n: 26 rows, and the longest row is the whole alphabet.
    return {"n": 26}
