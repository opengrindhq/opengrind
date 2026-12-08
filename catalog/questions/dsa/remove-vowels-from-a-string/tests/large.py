"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""

N = 10_000
ALPHABET = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ    "


def random_text(rng):
    return {"text": "".join(ALPHABET[rng.int(0, len(ALPHABET) - 1)] for _ in range(N))}


def vowel_row(rng):
    # Only vowels, both cases: the answer is empty.
    return {"text": "AEIOUaeiou" * (N // 10)}


def alternating_row(rng):
    # Consonant and vowel alternate, so every other character goes.
    return {"text": "ba" * (N // 2)}
