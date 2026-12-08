"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name."""

LETTERS = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ"
MIXED = LETTERS + "0123456789!?.,'-"
LIMIT = 50_000


def random_words(rng):
    # Words of 1 to 12 mixed characters, joined by single spaces, cut to the limit.
    words = []
    total = 0
    while total < LIMIT - 13:
        length = rng.int(1, 12)
        words.append("".join(MIXED[rng.int(0, len(MIXED) - 1)] for _ in range(length)))
        total += length + 1
    return {"s": " ".join(words)[:LIMIT].rstrip()}


def one_huge_word(rng):
    # One word of 50,000 letters: the longest line the limit allows.
    return {"s": "".join(LETTERS[rng.int(0, len(LETTERS) - 1)] for _ in range(LIMIT))}


def letters_spaced(rng):
    # 25,000 single-letter words joined by 24,999 spaces: a line of 49,999 characters.
    return {"s": " ".join(LETTERS[rng.int(0, len(LETTERS) - 1)] for _ in range(25_000))}
