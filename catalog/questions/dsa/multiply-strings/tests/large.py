"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

LENGTH = 200


def _digits(rng, length):
    # A number with no leading zero: the first digit is 1 to 9, the rest are 0 to 9.
    first = str(rng.int(1, 9))
    return first + "".join(str(rng.int(0, 9)) for _ in range(length - 1))


def large_random(rng):
    return {"num1": _digits(rng, LENGTH), "num2": _digits(rng, LENGTH)}


def large_all_nines(rng):
    return {"num1": "9" * LENGTH, "num2": "9" * LENGTH}


def large_power_of_ten(rng):
    return {"num1": "1" + "0" * (LENGTH - 1), "num2": "7" * LENGTH}
