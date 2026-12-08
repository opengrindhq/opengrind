"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 400_000
ALPHABET = "abcdefghijklmnopqrstuvwxyz"


def long_random(rng):
    return {"s": "".join(ALPHABET[rng.int(0, 25)] for _ in range(N))}


def long_pattern(rng):
    # The alphabet over and over: every letter repeats thousands of times.
    return {"s": (ALPHABET * (N // 26 + 1))[:N]}


def long_mostly_z(rng):
    return {"s": "z" * (N - 1) + "a"}


def two_blocks(rng):
    # Half a's, then half z's: every z is first seen far back, so a look-back walks past all the a's.
    return {"s": "a" * (N // 2) + "z" * (N // 2)}
