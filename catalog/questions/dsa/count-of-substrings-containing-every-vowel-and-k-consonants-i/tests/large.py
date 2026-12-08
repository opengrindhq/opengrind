"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 250
LETTERS = "abcdefghijklmnopqrstuvwxyz"
VOWELS = "aeiou"
CONSONANTS = "bcdfghjklmnpqrstvwxyz"


def random_letters(rng):
    return {"word": "".join(LETTERS[rng.int(0, 25)] for _ in range(N)), "k": rng.int(0, N - 5)}


def vowel_heavy(rng):
    # Mostly vowels, with a consonant now and then, so long substrings hold several vowel sets.
    word = "".join(VOWELS[rng.int(0, 4)] if rng.int(0, 9) < 8 else CONSONANTS[rng.int(0, 20)] for _ in range(N))
    return {"word": word, "k": 3}


def vowel_cycle(rng):
    # Every window of five letters holds every vowel, so the count is as large as it gets.
    return {"word": VOWELS * (N // 5), "k": 0}
