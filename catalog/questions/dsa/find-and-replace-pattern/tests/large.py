"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

LETTERS = "abcdefghijklmnopqrstuvwxyz"
PATTERN_LENGTH = 20
WORD_COUNT = 50


def _renamed(rng, pattern):
    # A word that matches the pattern: each distinct pattern letter becomes its own random letter.
    letters = sorted(set(pattern))
    table = dict(zip(letters, rng.sample(LETTERS, len(letters))))
    return "".join(table[ch] for ch in pattern)


def _random_word(rng, length):
    return "".join(LETTERS[rng.int(0, 25)] for _ in range(length))


def max_random(rng):
    # A four-letter alphabet makes repeats common. Half the words are renamings of the pattern, half are noise.
    pattern = "".join(LETTERS[rng.int(0, 3)] for _ in range(PATTERN_LENGTH))
    words = [_renamed(rng, pattern) for _ in range(WORD_COUNT // 2)]
    words += [_random_word(rng, PATTERN_LENGTH) for _ in range(WORD_COUNT // 2)]
    rng.shuffle(words)
    return {"words": words, "pattern": pattern}


def max_distinct(rng):
    # A pattern of twenty different letters: every word made of twenty different letters matches.
    pattern = "".join(rng.sample(LETTERS, PATTERN_LENGTH))
    words = ["".join(rng.sample(LETTERS, PATTERN_LENGTH)) for _ in range(WORD_COUNT)]
    return {"words": words, "pattern": pattern}


def max_tricky(rng):
    # A repeating shape. Each renaming gets one spot changed, which breaks the shape.
    pattern = "abcabcabcabcabcabcab"
    words = []
    for _ in range(WORD_COUNT // 2):
        word = _renamed(rng, pattern)
        words.append(word)
        spot = rng.int(1, PATTERN_LENGTH - 1)
        new_letter = LETTERS[(LETTERS.index(word[spot]) + rng.int(1, 25)) % 26]
        words.append(word[:spot] + new_letter + word[spot + 1:])
    rng.shuffle(words)
    return {"words": words, "pattern": pattern}
