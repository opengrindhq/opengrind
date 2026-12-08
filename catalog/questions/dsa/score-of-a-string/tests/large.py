"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name."""

N = 100


def random_word(rng):
    letters = []
    for _ in range(N):
        letters.append(chr(97 + rng.int(0, 25)))
    return {"s": "".join(letters)}


def random_word_b(rng):
    letters = []
    for _ in range(N):
        letters.append(chr(rng.int(97, 122)))
    return {"s": "".join(letters)}


def extremes(rng):
    # Alternates a and z, so every neighbouring gap is the widest possible.
    letters = []
    for i in range(N):
        letters.append("a" if i % 2 == 0 else "z")
    return {"s": "".join(letters)}
