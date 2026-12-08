"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

LETTERS = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789"
HALF = 100_000


def long_palindrome(rng):
    # A random half followed by its mirror image: a palindrome at the full length.
    half = "".join(LETTERS[rng.int(0, len(LETTERS) - 1)] for _ in range(HALF))
    return {"s": half + half[::-1]}


def long_near_miss(rng):
    # The same shape, but the last character breaks the match with the first one.
    half = "".join(LETTERS[rng.int(0, len(LETTERS) - 1)] for _ in range(HALF))
    chars = list(half + half[::-1])
    chars[-1] = "q" if chars[0].lower() != "q" else "r"
    return {"s": "".join(chars)}


def long_spaces(rng):
    # Two letters at the ends, with a long run of spaces between them that all get dropped.
    return {"s": "a" + " " * 199_998 + "a"}
