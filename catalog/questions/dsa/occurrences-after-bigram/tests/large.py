"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

LETTERS = "abcdefghijklmnopqrstuvwxyz"


def random_text(rng):
    # Words of one or two letters from a, b and c, so the pair "a b" turns up often. Filled up to 1000 characters.
    words = []
    length = 0
    while True:
        word = "".join("abc"[rng.int(0, 2)] for _ in range(rng.int(1, 2)))
        extra = len(word) + (1 if words else 0)
        if length + extra > 1000:
            break
        words.append(word)
        length += extra
    return {"text": " ".join(words), "first": "a", "second": "b"}


def long_words_text(rng):
    # Two ten-letter words chosen at random, mixed with short filler words, filled up to 1000 characters.
    first = "".join(LETTERS[rng.int(0, 25)] for _ in range(10))
    second = "".join(LETTERS[rng.int(0, 25)] for _ in range(10))
    pool = [first, second, "xy", "zq"]
    words = []
    length = 0
    while True:
        word = pool[rng.int(0, 3)]
        extra = len(word) + (1 if words else 0)
        if length + extra > 1000:
            break
        words.append(word)
        length += extra
    return {"text": " ".join(words), "first": first, "second": second}


def alternating_text(rng):
    # The same word 333 times: every position starts a pair, and the text is 998 characters long.
    return {"text": " ".join(["ab"] * 333), "first": "ab", "second": "ab"}
