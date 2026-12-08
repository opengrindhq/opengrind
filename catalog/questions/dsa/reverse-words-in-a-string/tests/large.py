"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

LETTERS = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789"
N = 10_000


def one_word(rng):
    return {"s": "".join(LETTERS[rng.int(0, 61)] for _ in range(N))}


def mixed_words(rng):
    pieces = []
    size = 0
    while size < N:
        word = "".join(LETTERS[rng.int(0, 61)] for _ in range(rng.int(1, 12)))
        gap = " " * rng.int(1, 3)
        pieces.append(word + gap)
        size += len(word) + len(gap)
    return {"s": "".join(pieces)[:N]}


def mostly_spaces(rng):
    chars = [" " if rng.int(0, 9) < 8 else LETTERS[rng.int(0, 61)] for _ in range(N)]
    chars[N // 2 - 1] = "q"
    chars[N // 2] = "z"
    return {"s": "".join(chars)}
