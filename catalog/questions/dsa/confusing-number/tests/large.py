"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name."""


def random_number(rng):
    # Any nine-digit number, so every test takes the full walk over the digits.
    return {"n": rng.int(100_000_000, 999_999_999)}


def rotatable_number(rng):
    # Nine digits, all of them valid to turn, with a non-zero first digit.
    first = "1689"[rng.int(0, 3)]
    rest = "".join("01689"[rng.int(0, 4)] for _ in range(8))
    return {"n": int(first + rest)}
