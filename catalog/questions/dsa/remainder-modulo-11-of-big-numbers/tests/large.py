"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def _digits(rng, length):
    # The first digit is never zero, so the number has no leading zeros.
    first = str(rng.int(1, 9))
    return first + "".join(str(rng.int(0, 9)) for _ in range(length - 1))


def random_digits(rng):
    # The longest allowed number, a million random digits.
    return {"number": _digits(rng, 1_000_000)}


def nines(rng):
    # A million nines: every digit is the same, and the answer is 0.
    return {"number": "9" * 1_000_000}


def random_medium(rng):
    return {"number": _digits(rng, 20_000)}
