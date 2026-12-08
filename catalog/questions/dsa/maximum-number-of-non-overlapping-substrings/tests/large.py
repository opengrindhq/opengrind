"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000
LETTERS = "abcdefghijklmnopqrstuvwxyz"


def random_text(rng):
    return {"s": "".join(LETTERS[rng.int(0, 25)] for _ in range(N))}


def runs_text(rng):
    # One block per letter, so every block is its own good substring.
    order = list(LETTERS)
    rng.shuffle(order)
    return {"s": "".join(ch * 3846 for ch in order)}


def small_alphabet(rng):
    return {"s": "".join("abcd"[rng.int(0, 3)] for _ in range(N))}
