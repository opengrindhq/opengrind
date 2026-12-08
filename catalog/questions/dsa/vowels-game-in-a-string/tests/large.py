"""Generators for the random and large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

N = 100_000
LETTERS = "abcdefghijklmnopqrstuvwxyz"
CONSONANTS = "bcdfghjklmnpqrstvwxyz"


def random_short(rng):
    length = rng.int(1, 40)
    return {"s": "".join(LETTERS[rng.int(0, 25)] for _ in range(length))}


def random_big(rng):
    # Random letters at the length limit.
    return {"s": "".join(LETTERS[rng.int(0, 25)] for _ in range(N))}


def big_consonants(rng):
    # No vowel anywhere at the length limit.
    return {"s": "".join(CONSONANTS[rng.int(0, 20)] for _ in range(N))}


def big_one_vowel(rng):
    # Consonants all the way, with one vowel at the very end.
    return {"s": "".join(CONSONANTS[rng.int(0, 20)] for _ in range(N - 1)) + "e"}
