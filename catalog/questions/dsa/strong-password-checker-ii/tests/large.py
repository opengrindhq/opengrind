"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name."""

LOWER = "abcdefghijklmnopqrstuvwxyz"
UPPER = "ABCDEFGHIJKLMNOPQRSTUVWXYZ"
DIGITS = "0123456789"
SPECIAL = "!@#$%^&*()-+"
N = 100


def long_strong(rng):
    # Four fixed characters cover every class; the rest are random, and never the same as the one before.
    alphabet = LOWER + UPPER + DIGITS + SPECIAL
    chars = ["a", "A", "1", "!"]
    while len(chars) < N:
        c = alphabet[rng.int(0, len(alphabet) - 1)]
        if c != chars[-1]:
            chars.append(c)
    return {"password": "".join(chars)}


def long_end_repeat(rng):
    # The same kind of password, except the final character repeats the one before it.
    alphabet = LOWER + UPPER + DIGITS + SPECIAL
    chars = ["a", "A", "1", "!"]
    while len(chars) < N:
        c = alphabet[rng.int(0, len(alphabet) - 1)]
        if c != chars[-1]:
            chars.append(c)
    chars[-1] = chars[-2]
    return {"password": "".join(chars)}


def long_no_digit(rng):
    # Long and varied, but with no digit anywhere.
    alphabet = LOWER + UPPER + SPECIAL
    chars = ["a", "A", "!"]
    while len(chars) < N:
        c = alphabet[rng.int(0, len(alphabet) - 1)]
        if c != chars[-1]:
            chars.append(c)
    return {"password": "".join(chars)}
