"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100


def random_words(rng):
    # Words of random length made from five letters, so many words end up with the same letters.
    words = []
    for _ in range(N):
        length = rng.int(1, 100)
        words.append("".join(chr(97 + rng.int(0, 4)) for _ in range(length)))
    return {"words": words}


def two_letter_words(rng):
    # Each word is a random mix of a and z, so only three letter sets are possible.
    words = []
    for _ in range(N):
        length = rng.int(1, 100)
        words.append("".join("a" if rng.int(0, 1) else "z" for _ in range(length)))
    return {"words": words}
