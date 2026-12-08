"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

LETTERS = "ABCDEFGHIJKLMNOPQRSTUVWXYZ"


def random_words(rng):
    # Words of random length, added while they still fit in 200 characters.
    parts = []
    total = 0
    while True:
        length = rng.int(1, 12)
        word = "".join(LETTERS[rng.int(0, 25)] for _ in range(length))
        extra = length if not parts else length + 1
        if total + extra > 200:
            break
        parts.append(word)
        total += extra
    return {"s": " ".join(parts)}


def one_long_word(rng):
    return {"s": "".join(LETTERS[rng.int(0, 25)] for _ in range(200))}
