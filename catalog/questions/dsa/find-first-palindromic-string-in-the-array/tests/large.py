"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def _letter(rng):
    return chr(rng.int(97, 122))


def limit_word(rng):
    # A 100-letter word that is not a palindrome, then a 100-letter word that is.
    return {"words": ["a" * 99 + "b", "c" * 100]}


def random_words(rng):
    words = ["".join(_letter(rng) for _ in range(rng.int(1, 100))) for _ in range(100)]
    return {"words": words}


def late_palindrome(rng):
    # Ninety-nine words that start with q and end with z, so none is a palindrome. One palindrome comes last.
    words = []
    for _ in range(99):
        middle = "".join(_letter(rng) for _ in range(rng.int(0, 20)))
        words.append("q" + middle + "z")
    words.append("x" * 60)
    return {"words": words}
