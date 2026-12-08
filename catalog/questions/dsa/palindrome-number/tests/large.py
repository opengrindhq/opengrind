"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_values(rng):
    # Any 32-bit integer, negative ones included.
    return {"x": rng.int(-2**31, 2**31 - 1)}


def random_palindrome(rng):
    # Four random digits, then their mirror image: an eight-digit palindrome that always fits in 32 bits.
    half = rng.int(1000, 9999)
    return {"x": int(str(half) + str(half)[::-1])}
