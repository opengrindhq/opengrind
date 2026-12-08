"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_text(rng):
    letters = "abcdefghijklmnopqrstuvwxyz"
    s = "".join(letters[rng.int(0, 25)] for _ in range(100))
    return {"s": s, "letter": letters[rng.int(0, 25)]}


def same_letters(rng):
    # Every character matches: the answer is the largest possible, 100.
    return {"s": "k" * 100, "letter": "k"}


def float_trap(rng):
    # 29 of 50 characters match: exactly 58 percent. Floating-point division lands a hair under 58.
    chars = ["q"] * 29 + ["z"] * 21
    rng.shuffle(chars)
    return {"s": "".join(chars), "letter": "q"}
