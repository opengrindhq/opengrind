"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000
LETTERS = "abc"


def alternating_palindrome(rng):
    # a b a b ... a: both ends match, and every round strips just one letter from each side.
    return {"s": "".join("a" if i % 2 == 0 else "b" for i in range(N - 1))}


def one_letter(rng):
    return {"s": "a" * N}


def random_letters(rng):
    # Random letters, but both ends hold the same letter, so some moves are possible.
    edge = LETTERS[rng.int(0, 2)]
    head = rng.int(1, 40)
    tail = rng.int(1, 40)
    middle = "".join(LETTERS[rng.int(0, 2)] for _ in range(N - head - tail))
    return {"s": edge * head + middle + edge * tail}
