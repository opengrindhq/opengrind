"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""

N = 100_000
ALPHA = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ"
CONSONANTS = "bcdfghjklmnpqrstvwxyzBCDFGHJKLMNPQRSTVWXYZ"


def random_text(rng):
    return {"s": "".join(ALPHA[rng.int(0, len(ALPHA) - 1)] for _ in range(N))}


def all_a(rng):
    return {"s": "a" * N}


def consonants_only(rng):
    return {"s": "".join(CONSONANTS[rng.int(0, len(CONSONANTS) - 1)] for _ in range(N))}
