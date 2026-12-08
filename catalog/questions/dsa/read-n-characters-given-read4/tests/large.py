"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the call sequence. Expected outputs are computed by the build, never written here."""

ALPHABET = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789"


def _text(rng, length):
    return "".join(ALPHABET[rng.int(0, 61)] for _ in range(length))


def _read(text, n):
    return {"calls": ["Solution", "read"], "inputs": [[text], [n, n]]}


def full_file_over_ask(rng):
    # The longest file at the limit, asked for the most characters allowed: the file runs out first.
    return _read(_text(rng, 500), 1000)


def full_file_exact_ask(rng):
    # The longest file, asked for exactly its length.
    return _read(_text(rng, 500), 500)


def ragged_random(rng):
    # A random file of near-maximum length, asked for more than it holds, so its short last chunk matters.
    return _read(_text(rng, rng.int(480, 499)), rng.int(900, 1000))
