"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 200
ALPHABET = "0123456789 +-.abcdefXYZ"


def max_length_random(rng):
    # Two hundred characters drawn from digits, spaces, signs, a dot and letters.
    return {"s": "".join(ALPHABET[rng.int(0, len(ALPHABET) - 1)] for _ in range(N))}


def max_length_digits(rng):
    # A minus sign and 199 digits: the number is far below the smallest 32-bit value, so the answer is -2^31.
    return {"s": "-" + "".join(str(rng.int(1, 9)) for _ in range(N - 1))}
