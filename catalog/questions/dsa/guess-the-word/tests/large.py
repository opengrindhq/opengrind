"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

LETTERS = "abcdefghijklmnopqrstuvwxyz"


def _word(rng, base=None):
    return "".join(chr(97 + rng.int(0, 25)) for _ in range(6)) if base is None else base


def random_words(rng):
    # A hundred unrelated six-letter words; the secret is one of them, with ten guesses allowed.
    words, seen = [], set()
    while len(words) < 100:
        w = _word(rng)
        if w not in seen:
            seen.add(w)
            words.append(w)
    return {"words": words, "master": {"secret": words[rng.int(0, 99)], "guesses": 10}}


def clustered_words(rng):
    # A hundred words that differ from one base word in only two to four places: most guesses share letters.
    base = _word(rng)
    words, seen = [], set()
    while len(words) < 100:
        w = list(base)
        for _ in range(rng.int(2, 4)):
            w[rng.int(0, 5)] = "abcdef"[rng.int(0, 5)]
        w = "".join(w)
        if w not in seen:
            seen.add(w)
            words.append(w)
    return {"words": words, "master": {"secret": words[rng.int(0, 99)], "guesses": 10}}
