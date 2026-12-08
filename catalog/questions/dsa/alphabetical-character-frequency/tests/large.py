"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""

N = 100_000
ALPHABET = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789 .,!?"


def random_row(rng):
    return {"s": "".join(ALPHABET[rng.int(0, len(ALPHABET) - 1)] for _ in range(N))}


def top_row(rng):
    # Only the highest printable character, so the answer is a single entry.
    return {"s": "~" * N}


def spaces_row(rng):
    # Nothing but spaces: every character is ignored and the answer is empty.
    return {"s": " " * N}
