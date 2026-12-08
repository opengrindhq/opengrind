"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 1000
LETTERS = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ"


def random_letters(rng):
    return {"s": "".join(LETTERS[rng.int(0, len(LETTERS) - 1)] for _ in range(N))}


def same_letters_shuffled(rng):
    # The second half holds the same letters as the first, in another order.
    first = [LETTERS[rng.int(0, len(LETTERS) - 1)] for _ in range(N // 2)]
    second = list(first)
    rng.shuffle(second)
    return {"s": "".join(first + second)}


def vowel_block(rng):
    # Five hundred vowels, then five hundred consonants: the halves are not alike.
    return {"s": "a" * (N // 2) + "b" * (N // 2)}
