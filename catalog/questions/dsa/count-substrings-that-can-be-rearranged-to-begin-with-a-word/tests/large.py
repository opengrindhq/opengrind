"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments. Expected outputs are computed by the build, never written here."""


def _letters(rng, count, alphabet):
    return "".join(chr(97 + rng.int(0, alphabet - 1)) for _ in range(count))


def three_letters(rng):
    return {"word1": _letters(rng, 1000000, 3), "word2": _letters(rng, 10000, 3)}


def one_letter(rng):
    return {"word1": "a" * 1000000, "word2": "a" * 10000}


def full_alphabet(rng):
    return {"word1": _letters(rng, 1000000, 26), "word2": _letters(rng, 10000, 26)}
