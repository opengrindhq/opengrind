"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""

N = 100_000
LETTERS = "abcdefghijklmnopqrstuvwxyz"


def random_small_k(rng):
    return {"s": "".join(LETTERS[rng.int(0, 25)] for _ in range(N)), "k": 3}


def wide_window(rng):
    # k is far above 26, so every window repeats a letter and the answer is 0.
    return {"s": "".join(LETTERS[rng.int(0, 25)] for _ in range(N)), "k": 5000}


def alphabet_cycle(rng):
    # A shuffled alphabet repeated to full length: every window of 26 letters is a permutation.
    letters = list(LETTERS)
    rng.shuffle(letters)
    base = "".join(letters)
    return {"s": (base * (N // 26 + 1))[:N], "k": 26}
