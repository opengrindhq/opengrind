"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

LIMIT = 100_000
LETTERS = "abcdefghijklmnopqrstuvwxyz"


def random_words(rng):
    # Random words of 1 to 12 letters, added until the next word would pass the limit. The first letter is capital.
    words, total = [], 0
    while True:
        word = "".join(LETTERS[rng.int(0, 25)] for _ in range(rng.int(1, 12)))
        extra = len(word) + (1 if words else 0)
        if total + extra > LIMIT:
            break
        words.append(word)
        total += extra
    text = " ".join(words)
    return {"text": text[0].upper() + text[1:]}


def one_letter_words(rng):
    # 50,000 one-letter words: every word has the same length.
    return {"text": " ".join(["Q"] + ["q"] * 49_999)}


def growing_words(rng):
    # Word k has k letters, so the lengths already rise from left to right.
    words, total, k = [], 0, 1
    while True:
        word = (LETTERS * (k // 26 + 1))[:k]
        extra = k + (1 if words else 0)
        if total + extra > LIMIT:
            break
        words.append(word)
        total += extra
        k += 1
    text = " ".join(words)
    return {"text": text[0].upper() + text[1:]}
