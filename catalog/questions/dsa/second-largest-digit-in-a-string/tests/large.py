"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

ALPHABET = "abcdefghijklmnopqrstuvwxyz0123456789"
LETTERS = "abcdefghijklmnopqrstuvwxyz"


def random_text(rng):
    return {"s": "".join(ALPHABET[rng.int(0, 35)] for _ in range(500))}


def one_digit_repeated(rng):
    # Every position holds a 7 except one, which holds a 3.
    chars = ["7"] * 500
    chars[rng.int(0, 499)] = "3"
    return {"s": "".join(chars)}


def letters_only(rng):
    return {"s": "".join(LETTERS[rng.int(0, 25)] for _ in range(500))}
