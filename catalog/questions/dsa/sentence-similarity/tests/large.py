"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

PAIRS = 1000


def _random_word(rng):
    return "".join(chr(97 + rng.int(0, 25)) for _ in range(rng.int(1, 20)))


def _name(i):
    # Distinct three-letter words that start with w.
    return "w" + chr(97 + i // 676 % 26) + chr(97 + i // 26 % 26) + chr(97 + i % 26)


def _pairs():
    # Each pair is a word and its partner, which starts with v instead of w.
    return [[_name(i), "v" + _name(i)[1:]] for i in range(PAIRS)]


def same_words(rng):
    words = [_random_word(rng) for _ in range(1000)]
    return {"sentence1": words, "sentence2": list(words), "similar_pairs": []}


def paired_true(rng):
    pairs = _pairs()
    rng.shuffle(pairs)
    return {
        "sentence1": [p[0] for p in pairs],
        "sentence2": [p[1] for p in pairs],
        "similar_pairs": pairs,
    }


def paired_false(rng):
    pairs = _pairs()
    rng.shuffle(pairs)
    sentence2 = [p[1] for p in pairs]
    # One word that no pair covers breaks the match.
    sentence2[500] = "zzzz"
    return {
        "sentence1": [p[0] for p in pairs],
        "sentence2": sentence2,
        "similar_pairs": pairs,
    }
