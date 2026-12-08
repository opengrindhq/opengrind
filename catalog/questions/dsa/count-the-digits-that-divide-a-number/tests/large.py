"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_digits(rng):
    # Nine digits, each from 1 to 9: a random number at the top of the range with no zero digit.
    value = 0
    for _ in range(9):
        value = value * 10 + rng.int(1, 9)
    return {"num": value}


def powers_digits(rng):
    # Nine digits drawn from 1, 2, 4 and 8, so many digits repeat and many of them divide the number.
    choices = [1, 2, 4, 8]
    value = 0
    for _ in range(9):
        value = value * 10 + choices[rng.int(0, 3)]
    return {"num": value}
