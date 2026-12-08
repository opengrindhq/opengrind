"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name."""


def random_word(rng):
    # A word of the longest allowed length, each letter chosen at random.
    return {"word": "".join(chr(97 + rng.int(0, 25)) for _ in range(100))}


def alternating_ends(rng):
    # The pointer swings between a and z every letter, so each step takes the short way round.
    return {"word": "az" * 50}


def all_a(rng):
    # Every letter is a, so the pointer never moves after the first letter.
    return {"word": "a" * 100}
