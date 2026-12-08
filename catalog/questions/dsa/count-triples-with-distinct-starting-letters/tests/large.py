"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""

N = 10_000
LETTERS = "cakes"


def _suffix(i):
    out = ""
    while True:
        out = chr(97 + i % 26) + out
        i //= 26
        if i == 0:
            return out


def _names(firsts):
    return [first + _suffix(i) for i, first in enumerate(firsts)]


def random_names(rng):
    return {"strings": _names([chr(97 + rng.int(0, 25)) for _ in range(N)])}


def balanced_names(rng):
    firsts = [LETTERS[i % 5] for i in range(N)]
    rng.shuffle(firsts)
    return {"strings": _names(firsts)}


def same_letter_names(rng):
    return {"strings": _names(["s"] * N)}
