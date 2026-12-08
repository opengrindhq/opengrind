"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 10_000
LETTERS = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ"


def _letter(rng):
    return LETTERS[rng.int(0, len(LETTERS) - 1)]


def _word(rng, low, high):
    return "".join(_letter(rng) for _ in range(rng.int(low, high)))


def one_word(rng):
    # A single word of the full allowed length.
    return {"s": "".join(_letter(rng) for _ in range(N))}


def random_text(rng):
    # Random letters and spaces, ending on a letter so there is always a last word.
    chars = []
    for _ in range(N - 1):
        if rng.int(0, 2) == 0:
            chars.append(" ")
        else:
            chars.append(_letter(rng))
    chars.append(_letter(rng))
    return {"s": "".join(chars)}


def padded_words(rng):
    # Many short words separated by one or two spaces, then a run of spaces that fills the rest.
    text = ""
    for _ in range(1_500):
        text += _word(rng, 1, 3) + " " * rng.int(1, 2)
    text += _word(rng, 1, 3)
    text += " " * (N - len(text))
    return {"s": text}
