"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""

ALPHABET = "abcdefghijklmnopqrstuvwxyz "


def random_text(rng):
    # 5000 characters from 27 symbols: many pairs repeat, so many merges happen.
    return {"text": "".join(ALPHABET[rng.int(0, 26)] for _ in range(5000)), "threshold": 2}


def periodic_text(rng):
    # A short pattern repeated to the length limit.
    return {"text": "ab" * 2500, "threshold": 2}


def all_spaces(rng):
    # Only spaces, at the length limit, with the highest threshold.
    return {"text": " " * 5000, "threshold": 10}
