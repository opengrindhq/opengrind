"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 1000
LETTERS = "abcdefghijklmnopqrstuvwxyz"
VOWELS = "aeiou"


def random_thousand(rng):
    words = []
    for _ in range(N):
        length = rng.int(1, 10)
        words.append("".join(LETTERS[rng.int(0, 25)] for _ in range(length)))
    return {"words": words, "left": rng.int(0, 300), "right": rng.int(700, N - 1)}


def all_longest(rng):
    # A thousand copies of the same ten-letter word: every one is a vowel string.
    return {"words": ["e" * 10 for _ in range(N)], "left": 0, "right": N - 1}


def vowel_ends(rng):
    # Most words start or end with a vowel, so the answer is large but not everything.
    words = []
    for _ in range(N):
        letters = [LETTERS[rng.int(0, 25)] for _ in range(rng.int(1, 10))]
        if rng.int(0, 2):
            letters[0] = VOWELS[rng.int(0, 4)]
        if rng.int(0, 2):
            letters[-1] = VOWELS[rng.int(0, 4)]
        words.append("".join(letters))
    return {"words": words, "left": rng.int(0, 99), "right": rng.int(900, N - 1)}
