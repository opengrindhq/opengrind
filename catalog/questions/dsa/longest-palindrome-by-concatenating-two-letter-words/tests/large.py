"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000
LETTERS = "abcdefghijklmnopqrstuvwxyz"


def all_same(rng):
    # Every word is a palindrome, so every pair of copies counts and the answer is the largest possible.
    return {"words": ["zz"] * N}


def random_letters(rng):
    # Two random letters from the whole alphabet for each word.
    return {"words": [LETTERS[rng.int(0, 25)] + LETTERS[rng.int(0, 25)] for _ in range(N)]}


def small_alphabet(rng):
    # Only a and b are used, so every word has its reverse in the list many times over.
    return {"words": ["ab"[rng.int(0, 1)] + "ab"[rng.int(0, 1)] for _ in range(N)]}
