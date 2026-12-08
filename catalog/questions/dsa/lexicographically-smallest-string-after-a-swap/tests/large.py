"""Generators for the large tests. Each takes the harness's seeded rng (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def last_swap(rng):
    # Only the final pair can be swapped, so a scan that gives up early gets it wrong.
    return {"s": "0" * 98 + "31"}


def random_digits(rng):
    return {"s": "".join(str(rng.int(0, 9)) for _ in range(100))}


def descending_digits(rng):
    # Digits fall from 9 to 0 in plateaus of ten. Neighbours that differ always differ in parity, so no swap is allowed.
    digits = [str(9 - (i * 10 // 100)) for i in range(100)]
    return {"s": "".join(digits)}
