"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 1000


def all_as(rng):
    # The longest word, every letter an a.
    return {"palindrome": "a" * N}


def random_palindrome(rng):
    # A random first half, mirrored to make a word of length 1000.
    half = [chr(ord("a") + rng.int(0, 25)) for _ in range(N // 2)]
    return {"palindrome": "".join(half + half[::-1])}


def late_break(rng):
    # The first non-a letter sits right at the middle of the word.
    half = ["a"] * 499 + ["b"]
    return {"palindrome": "".join(half + half[::-1])}
