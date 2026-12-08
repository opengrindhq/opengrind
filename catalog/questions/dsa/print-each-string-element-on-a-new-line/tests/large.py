"""Generators for the large tests. Each takes rng and returns the arguments by name."""

N = 100_000


def big_random(rng):
    letters = ["a", "b", "c", "d", "e", "f", "g", "h", "i", "j"]
    words = []
    for _ in range(N):
        length = rng.int(0, 8)
        words.append("".join(rng.sample(letters, length)))
    return {"words": words}


def big_repeat(rng):
    # The same two-letter word every time: duplicates at the size limit.
    return {"words": ["ab"] * N}


def big_empties(rng):
    # Roughly half the elements are empty strings, at the size limit.
    return {"words": ["" if rng.int(0, 1) == 0 else "x" for _ in range(N)]}
