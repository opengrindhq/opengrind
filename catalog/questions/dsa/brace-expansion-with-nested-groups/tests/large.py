"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

LETTERS = "abcdefghijklmnopqrstuvwxyz"


def _letter(rng):
    return LETTERS[rng.int(0, 25)]


def random_groups(rng):
    # Random letters, some as two-letter groups and some as plain letters, up to the 60-character limit.
    pieces = []
    length = 0
    while True:
        if rng.int(0, 1) == 0:
            piece = "{" + _letter(rng) + "," + _letter(rng) + "}"
        else:
            piece = _letter(rng)
        if length + len(piece) > 60:
            break
        pieces.append(piece)
        length += len(piece)
    return {"expression": "".join(pieces)}


def deep_nest(rng):
    # Each level wraps the one inside it as an alternative: 1 + 14 * 4 = 57 characters.
    expr = _letter(rng)
    for _ in range(14):
        expr = "{" + _letter(rng) + "," + expr + "}"
    return {"expression": expr}


def triple_groups(rng):
    return {"expression": "{a,b,c}" * 8}
