"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name."""

ALPHABET = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ"
VOWELS = "aeiouAEIOU"
CONSONANTS = "bcdfghjklmnpqrstvwxyzBCDFGHJKLMNPQRSTVWXYZ"
N = 100_000


def large_random(rng):
    return {"s": "".join(ALPHABET[rng.int(0, 51)] for _ in range(N))}


def large_vowels(rng):
    return {"s": "".join(VOWELS[rng.int(0, 9)] for _ in range(N))}


def large_consonants(rng):
    return {"s": "".join(CONSONANTS[rng.int(0, 41)] for _ in range(N))}
