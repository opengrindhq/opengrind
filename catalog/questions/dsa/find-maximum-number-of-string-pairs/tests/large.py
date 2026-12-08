"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 50
LETTERS = "abcdefghijklmnopqrstuvwxyz"
ALL_WORDS = [x + y for x in LETTERS for y in LETTERS]
PALINDROMES = [x + x for x in LETTERS]
ONE_ORIENTATION = [x + y for x in LETTERS for y in LETTERS if x < y]


def random_words(rng):
    return {"words": rng.sample(ALL_WORDS, N)}


def pairs_heavy(rng):
    # Twenty-five words and their reversals, shuffled into a list, so every word has a partner.
    base = rng.sample(ONE_ORIENTATION, 25)
    words = base + [w[1] + w[0] for w in base]
    rng.shuffle(words)
    return {"words": words}


def palindromes_and_singles(rng):
    # Palindromes plus words whose reversal is never in the list, so no pair can form.
    return {"words": rng.sample(PALINDROMES, 26) + rng.sample(ONE_ORIENTATION, 24)}
