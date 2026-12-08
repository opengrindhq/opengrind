"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 50_000
LETTERS = "abcdefghijklmnopqrstuvwxyz"


def runs_of_letters(rng):
    # Each letter fills one run, so every letter is its own special piece.
    letters = list(LETTERS)
    rng.shuffle(letters)
    cuts = sorted(rng.sample(range(1, N), 25))
    bounds = [0] + cuts + [N]
    parts = [letters[i] * (bounds[i + 1] - bounds[i]) for i in range(26)]
    return {"s": "".join(parts), "k": 26}


def sliding_window(rng):
    # Blocks of 2,000 letters, each drawn from a small window of the alphabet that moves along.
    chars = []
    for i in range(N):
        base = (i // 2_000) % 26
        chars.append(LETTERS[(base + rng.int(0, 2)) % 26])
    return {"s": "".join(chars), "k": 10}


def three_letters(rng):
    # A random string over three letters: every letter is spread across the whole string.
    return {"s": "".join(LETTERS[rng.int(0, 2)] for _ in range(N)), "k": 1}
