"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

LETTERS = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ"


def _letters(rng, n):
    return [LETTERS[rng.int(0, len(LETTERS) - 1)] for _ in range(n)]


def _sentence(rng, limit):
    # Words of 1 to 9 letters with single spaces between them, at most `limit` characters in all.
    out = []
    while True:
        w = rng.int(1, 9)
        extra = 1 if out else 0
        if len(out) + extra + w > limit:
            return out
        if out:
            out.append(" ")
        out.extend(_letters(rng, w))


def random_words(rng):
    return {"s": _sentence(rng, 99990)}


def one_word(rng):
    return {"s": _letters(rng, 100000)}


def two_long_words(rng):
    first = _letters(rng, 50000)
    second = _letters(rng, 49999)
    return {"s": first + [" "] + second}
