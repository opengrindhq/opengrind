"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

LETTERS = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ"
CONSONANTS = "bcdfghjklmnpqrstvwxyz"
VOWELS = "aeiou"
N = 5000


def random_words(rng):
    words = []
    for _ in range(N):
        length = rng.int(1, 7)
        words.append("".join(LETTERS[rng.int(0, 51)] for _ in range(length)))
    queries = []
    for _ in range(N):
        chars = list(words[rng.int(0, N - 1)])
        for i, c in enumerate(chars):
            roll = rng.int(0, 5)
            if roll == 0:
                chars[i] = c.swapcase()
            elif roll == 1 and c.lower() in VOWELS:
                swapped = VOWELS[rng.int(0, 4)]
                chars[i] = swapped.upper() if c.isupper() else swapped
        queries.append("".join(chars))
    return {"wordlist": words, "queries": queries}


def no_match_words(rng):
    # No word has a vowel, and every query starts with one, so no stage ever matches.
    words = ["".join(CONSONANTS[rng.int(0, 20)] for _ in range(7)) for _ in range(N)]
    queries = [VOWELS[rng.int(0, 4)] + "".join(CONSONANTS[rng.int(0, 20)] for _ in range(6)) for _ in range(N)]
    return {"wordlist": words, "queries": queries}
