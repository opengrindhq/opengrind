"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""

# Words run up to the limit of 10^5 letters, all lowercase.
LETTERS = "abcdefghijklmnopqrstuvwxyz"
N = 100000


def random_word(rng, n, alphabet):
    return "".join(alphabet[rng.int(0, len(alphabet) - 1)] for _ in range(n))


def random_medium(rng):
    word1 = random_word(rng, rng.int(1, 30), LETTERS[: rng.int(1, 5)])
    word2 = random_word(rng, rng.int(1, 30), LETTERS[rng.int(0, 20):])
    return {"word1": word1, "word2": word2}


def random_large(rng):
    word1 = random_word(rng, N, LETTERS[: rng.int(1, 26)])
    word2 = random_word(rng, N, LETTERS[rng.int(0, 25):])
    return {"word1": word1, "word2": word2}


def full_alphabet(rng):
    # Both words use all 26 letters, in different orders.
    return {"word1": (LETTERS * 3847)[:N], "word2": (LETTERS[::-1] * 3847)[:N]}


def one_letter_big(rng):
    return {"word1": "a" * N, "word2": random_word(rng, N, "bc")}
