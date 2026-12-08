"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000
ALPHABET = "abcdefghijklmnopqrstuvwxyz"


def alphabet_repeat(rng):
    # The alphabet over and over, then a short tail: every stretch stops at z.
    return {"s": ALPHABET * 3846 + "abcd"}


def random_letters(rng):
    return {"s": "".join(chr(rng.int(97, 122)) for _ in range(N))}
