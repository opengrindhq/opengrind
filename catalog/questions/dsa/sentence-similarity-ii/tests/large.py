"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

LETTERS = "abcdefghijklmnopqrstuvwxyz"
LENGTH = 1000
VOCAB = 200


def word(n):
    # A three-letter word for each n below 17,576, so every word uses letters only and is unique.
    return LETTERS[n // 676 % 26] + LETTERS[n // 26 % 26] + LETTERS[n % 26]


def long_chain(rng):
    # Words 0 to 999 are linked in a line, so every word in the first sentence is similar to the mirrored one.
    pairs = [[word(i), word(i + 1)] for i in range(LENGTH - 1)]
    s1 = [word(i) for i in range(LENGTH)]
    s2 = [word(LENGTH - 1 - i) for i in range(LENGTH)]
    return {"sentence1": s1, "sentence2": s2, "similar_pairs": pairs}


def long_chain_broken(rng):
    # The same line, but the last word of the second sentence was never linked to anything.
    pairs = [[word(i), word(i + 1)] for i in range(LENGTH - 1)]
    s1 = [word(i) for i in range(LENGTH)]
    s2 = [word(LENGTH - 1 - i) for i in range(LENGTH)]
    s2[-1] = word(LENGTH)
    return {"sentence1": s1, "sentence2": s2, "similar_pairs": pairs}


def random_vocabulary(rng):
    # Random pairs over a small vocabulary, with a second sentence that copies the first half of the time.
    vocab = [word(i) for i in range(VOCAB)]
    pairs = []
    for _ in range(2000):
        x = rng.int(0, VOCAB - 1)
        y = rng.int(0, VOCAB - 2)
        if y >= x:
            y += 1
        pairs.append([vocab[x], vocab[y]])
    s1 = [vocab[rng.int(0, VOCAB - 1)] for _ in range(LENGTH)]
    s2 = [w if rng.int(0, 1) == 0 else vocab[rng.int(0, VOCAB - 1)] for w in s1]
    return {"sentence1": s1, "sentence2": s2, "similar_pairs": pairs}
