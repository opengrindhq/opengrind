"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""

N = 100_000
LETTERS = 'abcdefghijklmnopqrstuvwxyz'
VOWELS = 'aeiou'


def random_text(rng):
    return {"s": "".join(LETTERS[rng.int(0, 25)] for _ in range(N))}


def all_z(rng):
    return {"s": "z" * N}


def vowels_only(rng):
    return {"s": "".join(VOWELS[rng.int(0, 4)] for _ in range(N))}
