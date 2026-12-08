"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""

LETTERS = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ"


def full_line(rng):
    # Random words in mixed case, added until the next word would take the sentence past 150 characters.
    words = []
    length = 0
    while True:
        size = rng.int(1, 9)
        word = ""
        for _ in range(size):
            word += LETTERS[rng.int(0, 51)]
        extra = size if not words else size + 1
        if length + extra > 150:
            break
        words.append(word)
        length += extra
    return {"sentence": " ".join(words)}


def single_letters(rng):
    # 75 one-letter words: the longest possible count of words, so the largest suffixes.
    words = []
    for _ in range(75):
        words.append(LETTERS[rng.int(0, 51)])
    return {"sentence": " ".join(words)}
