"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

ALPHABET = "abcdefghijklmnopqrstuvwxyz"


def random_long(rng):
    # A 500-letter name, each letter typed once or twice: at most 1000 letters on screen.
    name = [ALPHABET[rng.int(0, 25)] for _ in range(500)]
    typed = []
    for letter in name:
        typed.extend([letter] * rng.int(1, 2))
    return {"name": "".join(name), "typed": "".join(typed)}


def all_same(rng):
    return {"name": "a" * 1000, "typed": "a" * 1000}


def one_letter_off(rng):
    # Same length, so every letter must be typed exactly once. The last letter is wrong.
    name = [ALPHABET[rng.int(0, 25)] for _ in range(1000)]
    last = ALPHABET.index(name[-1])
    typed = name[:-1] + [ALPHABET[(last + 1) % 26]]
    return {"name": "".join(name), "typed": "".join(typed)}
