"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

LETTERS = "abcdefghijklmnopqrstuvwxyz"


def _word(rng, alphabet, length=30):
    return "".join(alphabet[rng.int(0, len(alphabet) - 1)] for _ in range(length))


def binary_pair(rng):
    # Two binary-looking strings at the length limit: many short palindromes, few long ones.
    return {"s": _word(rng, "ab"), "t": _word(rng, "ab")}


def letters_pair(rng):
    return {"s": _word(rng, LETTERS), "t": _word(rng, LETTERS)}


def mirror_pair(rng):
    # t is s reversed, so the best answer joins the whole of s to the whole of t: a palindrome of length 60.
    s = _word(rng, LETTERS)
    return {"s": s, "t": s[::-1]}
