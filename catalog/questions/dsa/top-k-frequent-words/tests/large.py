"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

ALPHABET = "abcdefghijklmnopqrstuvwxyz"


def _word(rng, letters, low, high):
    n = rng.int(low, high)
    return "".join(letters[rng.int(0, len(letters) - 1)] for _ in range(n))


def small_mix(rng):
    words = [_word(rng, "abcd", 1, 3) for _ in range(40)]
    return {"words": words, "k": rng.int(1, len(set(words)))}


def small_letters(rng):
    words = [_word(rng, "xyz", 1, 2) for _ in range(60)]
    return {"words": words, "k": rng.int(1, len(set(words)))}


def repeats_max(rng):
    # Twenty words, each shown many times: almost every count is a tie that the alphabet must break.
    pool = [_word(rng, ALPHABET, 1, 10) for _ in range(20)]
    words = [pool[rng.int(0, len(pool) - 1)] for _ in range(500)]
    return {"words": words, "k": rng.int(1, len(set(words)))}


def random_max(rng):
    words = [_word(rng, ALPHABET, 1, 10) for _ in range(500)]
    return {"words": words, "k": rng.int(1, len(set(words)))}
