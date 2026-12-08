"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_nine_digit(rng):
    return {"num": rng.int(100_000_000, 999_999_999)}


def top_range(rng):
    return {"num": rng.int(900_000_000, 999_999_999)}


def nine_digit_armstrong(rng):
    # Fixed, not random: each digit raised to the ninth power adds back up to this number.
    return {"num": 146_511_208}
