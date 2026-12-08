"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

M = 100
L = 100


def random_words(rng):
    words = []
    for _ in range(M):
        length = rng.int(1, L)
        words.append("".join([chr(97 + rng.int(0, 2)) for _ in range(length)]))
    return {"words": words}


def anagram_block(rng):
    # One random base string of 100 letters; every word is a rearrangement of it.
    base = [chr(97 + rng.int(0, 25)) for _ in range(L)]
    words = []
    for _ in range(M):
        word = list(base)
        rng.shuffle(word)
        words.append("".join(word))
    return {"words": words}


def one_letter_blocks(rng):
    # Each word repeats one letter, a or b, so the answer is usually empty.
    words = []
    for _ in range(M):
        letter = chr(97 + rng.int(0, 1))
        words.append(letter * L)
    return {"words": words}
