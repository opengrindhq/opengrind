"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name."""

LETTERS = "abcdefghijklmnopqrstuvwxyz"
VOWELS = "aeiou"


def random_word(rng):
    # 100 letters drawn from the whole alphabet.
    return {"word": "".join(LETTERS[rng.int(0, 25)] for _ in range(100))}


def vowel_heavy(rng):
    # About four letters in five are vowels, so long vowel stretches appear and many substrings qualify.
    chars = []
    for _ in range(100):
        if rng.int(0, 9) < 8:
            chars.append(VOWELS[rng.int(0, 4)])
        else:
            chars.append(LETTERS[rng.int(0, 25)])
    return {"word": "".join(chars)}


def vowel_cycle(rng):
    # The whole word is one vowel run, so many substrings qualify.
    return {"word": "aeiou" * 20}
