"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def _digits(rng, count):
    return "".join(str(rng.int(0, 9)) for _ in range(count))


def twenty_random(rng):
    return {"s": _digits(rng, 20)}


def twenty_zero_led(rng):
    # A leading zero at the start of a 20-digit string: no part may start with it.
    return {"s": "0" + _digits(rng, 19)}


def dozen_random(rng):
    # Four three-digit parts from 100 to 255: the one address that uses all twelve digits.
    return {"s": "".join(str(rng.int(100, 255)) for _ in range(4))}
