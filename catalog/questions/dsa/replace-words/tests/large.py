"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

LETTERS = "abcdefghijklmnopqrstuvwxyz"


def one_letter_giant(rng):
    # Every root and every word is a run of the same letter: the longest possible comparisons.
    dictionary = ["a" * rng.int(1, 100) for _ in range(1000)]
    sentence = " ".join(["a" * 999] * 1000)
    return {"dictionary": dictionary, "sentence": sentence}


def mixed_random(rng):
    # Random roots over four letters; each word starts with a random root and then adds random letters.
    letters = "abcd"
    roots = ["".join(letters[rng.int(0, 3)] for _ in range(rng.int(1, 100))) for _ in range(1000)]
    words = []
    for _ in range(1000):
        root = roots[rng.int(0, 999)]
        tail = "".join(letters[rng.int(0, 3)] for _ in range(rng.int(0, 890)))
        words.append(root + tail)
    return {"dictionary": roots, "sentence": " ".join(words)}
