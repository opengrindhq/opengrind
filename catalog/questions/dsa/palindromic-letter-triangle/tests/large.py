"""Generator for the large test. It takes the harness's seeded rng and returns the arguments by name."""


def max_row(rng):
    # The largest allowed triangle: 26 rows, the widest row has 52 letters.
    return {"n": 26}
