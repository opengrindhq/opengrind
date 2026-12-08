"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 5000


def random_letters(rng):
    return {"s": "".join(chr(97 + rng.int(0, 25)) for _ in range(N))}


def shuffled_palindrome(rng):
    # Half random letters, mirrored, then shuffled: always a permutation of a palindrome.
    half = [chr(97 + rng.int(0, 25)) for _ in range(N // 2)]
    letters = half + half[::-1]
    rng.shuffle(letters)
    return {"s": "".join(letters)}


def one_letter(rng):
    return {"s": "z" * N}
