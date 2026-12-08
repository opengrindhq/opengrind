"""Generators for the random and large tests. Each takes the harness's seeded rng and returns the arguments by name."""


def units_missing(rng):
    tens = rng.int(1, 9)
    c = rng.int(1, 9)
    d = rng.int(0, 9)
    b = tens * 10 + d
    return {"equation": f"{b * c} / {tens}x = {c}"}


def tens_missing(rng):
    units = rng.int(0, 9)
    c = rng.int(1, 9)
    d = rng.int(1, 9)
    b = d * 10 + units
    return {"equation": f"{b * c} / x{units} = {c}"}


def max_units(rng):
    # Tens digit 9 and multiplier 9: A is close to the largest possible value (891), with the answer in the units place.
    d = rng.int(0, 8)
    return {"equation": f"{(90 + d) * 9} / 9x = 9"}


def max_tens(rng):
    # Units digit 9 and multiplier 9: A can be as large as 891, with the answer in the tens place.
    d = rng.int(1, 9)
    return {"equation": f"{(d * 10 + 9) * 9} / x9 = 9"}
