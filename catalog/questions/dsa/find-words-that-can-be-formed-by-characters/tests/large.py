"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

WORDS = 1000


def random_words(rng):
    # Five letters only, so many words can be spelled from chars and many can't.
    chars = "".join(chr(rng.int(97, 101)) for _ in range(100))
    words = ["".join(chr(rng.int(97, 101)) for _ in range(rng.int(1, 100))) for _ in range(WORDS)]
    return {"words": words, "chars": chars}


def same_letter_words(rng):
    # Every word needs exactly the letters chars holds, so every word counts.
    return {"words": ["a" * 100] * WORDS, "chars": "a" * 100}


def wide_alphabet_words(rng):
    # Six letters in the words and five in chars, so any word containing the sixth letter fails.
    chars = "".join(chr(rng.int(97, 101)) for _ in range(100))
    words = ["".join(chr(rng.int(97, 102)) for _ in range(rng.int(1, 100))) for _ in range(WORDS)]
    return {"words": words, "chars": chars}
