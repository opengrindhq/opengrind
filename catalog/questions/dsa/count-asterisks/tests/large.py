"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

LETTERS = "abcdefghijklmnopqrstuvwxyz"


def random_text(rng):
    alphabet = LETTERS + "|*"
    chars = [alphabet[rng.int(0, len(alphabet) - 1)] for _ in range(999)]
    # Keep the bars even in number: add one more bar or one more letter to reach 1000 characters.
    chars.append("|" if chars.count("|") % 2 else "a")
    return {"s": "".join(chars)}


def star_bars(rng):
    return {"s": "*|" * 500}


def letters_only(rng):
    return {"s": "".join(LETTERS[rng.int(0, 25)] for _ in range(1000))}
