"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 1000
LETTERS = "abcdefghijklmnopqrstuvwxyz"


def random_text(rng):
    # The block length divides 1,000, so the string splits evenly into blocks.
    k = [1, 2, 4, 5, 8, 10, 20, 25, 40, 50, 100][rng.int(0, 10)]
    return {"s": "".join(LETTERS[rng.int(0, 25)] for _ in range(N)), "k": k}


def all_z_long(rng):
    # Every letter is z, so every block sums to the same value and the answer repeats one letter.
    return {"s": "z" * N, "k": 100}


def cycling_letters(rng):
    # The alphabet repeated to 1,000 letters, cut into blocks of 25.
    return {"s": (LETTERS * (N // 26 + 1))[:N], "k": 25}
