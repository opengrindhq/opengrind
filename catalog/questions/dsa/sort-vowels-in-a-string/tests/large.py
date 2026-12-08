"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000
LETTERS = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ"
VOWELS = "AEIOUaeiou"


def random_letters(rng):
    return {"s": "".join(LETTERS[rng.int(0, 51)] for _ in range(N))}


def vowels_only(rng):
    return {"s": "".join(VOWELS[rng.int(0, 9)] for _ in range(N))}


def capital_block(rng):
    # Half lowercase a, then half capital U: every capital must jump in front of every lowercase vowel.
    return {"s": "a" * (N // 2) + "U" * (N // 2)}
