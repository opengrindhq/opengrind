"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_digits(rng):
    # Two 100-digit numbers; the leading digit is never zero.
    first = [rng.int(1, 9)] + [rng.int(0, 9) for _ in range(99)]
    second = [rng.int(1, 9)] + [rng.int(0, 9) for _ in range(99)]
    return {"first": first, "second": second}


def all_nines(rng):
    # The largest inputs: every column of the product gets a full set of pairs.
    return {"first": [9] * 100, "second": [9] * 100}


def long_by_single(rng):
    # A long number times one digit: one long row, no inner loop to speak of.
    return {"first": [rng.int(1, 9) for _ in range(100)], "second": [rng.int(1, 9)]}
