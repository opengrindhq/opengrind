"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_words(rng):
    # Two 1000-letter words over the whole alphabet.
    first = "".join(chr(97 + rng.int(0, 25)) for _ in range(1000))
    second = "".join(chr(97 + rng.int(0, 25)) for _ in range(1000))
    return {"word1": first, "word2": second}


def two_letters(rng):
    # Only a and b, so many palindromes exist and the answer runs long.
    first = "".join(chr(97 + rng.int(0, 1)) for _ in range(1000))
    second = "".join(chr(97 + rng.int(0, 1)) for _ in range(1000))
    return {"word1": first, "word2": second}


def all_a(rng):
    # Every letter is a: the largest possible answer.
    return {"word1": "a" * 1000, "word2": "a" * 1000}
