"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 200_000
LETTERS = "abcdefghijklmnopqrstuvwxyz"
VOWELS = "aeiou"
CONSONANTS = "bcdfghjklmnpqrstvwxyz"


def large_vowel_stripe(rng):
    # The five vowels repeat for the full length with no consonant, so the count runs past 32 bits.
    return {"word": ("aeiou" * (N // 5)), "k": 0}


def large_random(rng):
    # Random letters with a large k: most starts have to scan far before the consonants pass k.
    word = "".join(LETTERS[rng.int(0, 25)] for _ in range(N))
    return {"word": word, "k": rng.int(1500, 2500)}


def large_sparse_vowels(rng):
    # About one letter in forty is a vowel, so consonant runs are long and k has to be large to reach the vowels.
    chars = []
    for _ in range(N):
        if rng.int(0, 39) == 0:
            chars.append(VOWELS[rng.int(0, 4)])
        else:
            chars.append(CONSONANTS[rng.int(0, len(CONSONANTS) - 1)])
    return {"word": "".join(chars), "k": rng.int(250, 350)}
