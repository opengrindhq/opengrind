"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

TOKEN_CHARS = "abcdefghijklmnopqrstuvwxyz0123456789-!.,"
PIECES = ["go", "ab-cd", "x!", "-", "a1", "k.l", "hi,", "e-f.", "zz", "!", "q9-r", "m,n"]
LIMIT = 1000


def random_text(rng):
    alphabet = TOKEN_CHARS + " "
    return {"sentence": "".join(alphabet[rng.int(0, len(alphabet) - 1)] for _ in range(LIMIT))}


def word_salad(rng):
    out = ""
    while True:
        piece = PIECES[rng.int(0, len(PIECES) - 1)]
        if len(out) + len(piece) + 1 > LIMIT:
            break
        out = out + piece + " "
    return {"sentence": out.rstrip()}


def ragged_gaps(rng):
    out = ""
    while True:
        length = rng.int(1, 4)
        token = "".join(TOKEN_CHARS[rng.int(0, len(TOKEN_CHARS) - 1)] for _ in range(length))
        gap = " " * rng.int(1, 3)
        if len(out) + len(token) + len(gap) > LIMIT:
            break
        out = out + token + gap
    return {"sentence": out.rstrip()}
