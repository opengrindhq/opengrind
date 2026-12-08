"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 1000
CHARS = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789"


def wide_text(rng):
    return {"s": "".join(CHARS[rng.int(0, len(CHARS) - 1)] for _ in range(N))}


def one_letter(rng):
    return {"s": "a" * N}


def mirror_text(rng):
    # A random half followed by its reverse: the whole string is one palindrome.
    half = "".join(CHARS[rng.int(0, len(CHARS) - 1)] for _ in range(N // 2))
    return {"s": half + half[::-1]}
