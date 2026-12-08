"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def many_short_words(rng):
    # Words of one to six letters from a five-letter alphabet, until the sentence is close to the limit.
    words = []
    size = 0
    while size < 99_990:
        word = "".join("abcde"[rng.int(0, 4)] for _ in range(rng.int(1, 6)))
        words.append(word)
        size += len(word) + 1
    return {"s": " ".join(words)}


def one_long_word(rng):
    # One word of 100,000 letters from a three-letter alphabet, so every letter repeats many times.
    return {"s": "".join("abc"[rng.int(0, 2)] for _ in range(100_000))}


def long_words(rng):
    # Forty words of 2,499 random letters each: 99,999 characters in all.
    words = ["".join(chr(97 + rng.int(0, 25)) for _ in range(2499)) for _ in range(40)]
    return {"s": " ".join(words)}
