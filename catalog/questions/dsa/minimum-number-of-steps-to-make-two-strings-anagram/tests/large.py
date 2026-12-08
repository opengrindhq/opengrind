"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 50_000
LETTERS = "abcdefghijklmnopqrstuvwxyz"


def random_pair(rng):
    # Two unrelated strings of random lowercase letters.
    s = "".join(LETTERS[rng.int(0, 25)] for _ in range(N))
    t = "".join(LETTERS[rng.int(0, 25)] for _ in range(N))
    return {"s": s, "t": t}


def one_letter_pair(rng):
    # No letter of s appears anywhere in t: every position of t must change.
    return {"s": "a" * N, "t": "b" * N}


def shuffled_pair(rng):
    # t holds the same letters as s, only in a random order, so no step is needed.
    s = [LETTERS[rng.int(0, 25)] for _ in range(N)]
    t = list(s)
    rng.shuffle(t)
    return {"s": "".join(s), "t": "".join(t)}
