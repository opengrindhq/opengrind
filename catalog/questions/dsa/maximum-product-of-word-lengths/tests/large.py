"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def full_length_pair(rng):
    return {"words": ["a" * 1000, "b" * 1000]}


def split_alphabet(rng):
    # Even positions use letters a to m and odd positions use n to z, so the best pairs cross the two halves.
    words = []
    for i in range(1000):
        base = 97 if i % 2 == 0 else 110
        length = rng.int(1, 1000)
        words.append("".join(chr(base + rng.int(0, 12)) for _ in range(length)))
    return {"words": words}


def shared_letters(rng):
    # Random words over the whole alphabet: long ones hold almost every letter, so only short ones can pair.
    words = []
    for _ in range(1000):
        length = rng.int(1, 1000)
        words.append("".join(chr(97 + rng.int(0, 25)) for _ in range(length)))
    return {"words": words}


def uniform_letters(rng):
    # Each word repeats one letter at full length, so words with different letters all pair up.
    return {"words": [chr(97 + i % 26) * 1000 for i in range(1000)]}
