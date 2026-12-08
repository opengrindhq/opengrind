"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

LETTERS = "abcdefghij"


def _word(rng, letters, lo, hi):
    return "".join(letters[rng.int(0, len(letters) - 1)] for _ in range(rng.int(lo, hi)))


def random_mix(rng):
    # Fifty stickers over ten letters, and a full-length target over the same letters.
    stickers = [_word(rng, LETTERS, 1, 10) for _ in range(50)]
    return {"stickers": stickers, "target": _word(rng, LETTERS, 15, 15)}


def random_missing(rng):
    # The target ends in a letter that no sticker has, so the answer is -1.
    stickers = [_word(rng, LETTERS[:9], 1, 10) for _ in range(50)]
    return {"stickers": stickers, "target": _word(rng, LETTERS[:9], 14, 14) + "j"}


def random_repeats(rng):
    # Three letters only: the same few leftovers come up again and again.
    stickers = [_word(rng, "abc", 1, 10) for _ in range(50)]
    return {"stickers": stickers, "target": _word(rng, "abc", 15, 15)}
