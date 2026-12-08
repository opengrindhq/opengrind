"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_words(rng):
    # Both words at the length limit, with random letters.
    return {
        "word1": "".join(chr(97 + rng.int(0, 25)) for _ in range(100)),
        "word2": "".join(chr(97 + rng.int(0, 25)) for _ in range(100)),
    }


def long_first(rng):
    # The first word is at the limit and the second has one letter, so the first word's tail is long.
    return {"word1": "".join(chr(97 + rng.int(0, 25)) for _ in range(100)), "word2": chr(97 + rng.int(0, 25))}


def short_first(rng):
    # The first word has one letter, so the second word's tail is long.
    return {"word1": chr(97 + rng.int(0, 25)), "word2": "".join(chr(97 + rng.int(0, 25)) for _ in range(100))}
