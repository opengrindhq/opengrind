"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def _letters(rng, count, alphabet_size):
    return "".join(chr(97 + rng.int(0, alphabet_size - 1)) for _ in range(count))


def random_pairs(rng):
    # 50,000 two-letter words over a, b, c and d: many words share a first letter, few share two.
    return {"words": [_letters(rng, 2, 4) for _ in range(50_000)], "k": rng.int(2, 40)}


def random_singles(rng):
    # 100,000 one-letter words: the most words allowed, with plenty of repeats.
    return {"words": [_letters(rng, 1, 26) for _ in range(100_000)], "k": rng.int(1, 300)}


def long_stem(rng):
    # Ten words at the longest length, all starting with one long stem, so the shared prefix is deep.
    stem = _letters(rng, 9_990, 2)
    return {"words": [stem + _letters(rng, 10, 2) for _ in range(10)], "k": rng.int(2, 9)}
