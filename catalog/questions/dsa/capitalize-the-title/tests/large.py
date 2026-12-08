"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_title(rng):
    alphabet = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ"
    words, total = [], 0
    while True:
        size = rng.int(1, 9)
        extra = size + (1 if words else 0)
        if total + extra > 100:
            break
        words.append("".join(alphabet[rng.int(0, 51)] for _ in range(size)))
        total += extra
    return {"title": " ".join(words)}


def long_word(rng):
    # One word of the full 100 letters: only its first letter changes case.
    alphabet = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ"
    return {"title": "".join(alphabet[rng.int(0, 51)] for _ in range(100))}


def many_short(rng):
    # Only one- and two-letter words, filling the limit: every one must come out lower case.
    alphabet = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ"
    words, total = [], 0
    while True:
        size = rng.int(1, 2)
        extra = size + (1 if words else 0)
        if total + extra > 100:
            break
        words.append("".join(alphabet[rng.int(0, 51)] for _ in range(size)))
        total += extra
    return {"title": " ".join(words)}
