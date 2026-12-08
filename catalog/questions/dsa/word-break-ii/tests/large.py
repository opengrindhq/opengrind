"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def _word(rng, lo, hi, alphabet):
    return "".join(chr(97 + rng.int(0, alphabet - 1)) for _ in range(rng.int(lo, hi)))


def _distinct_words(rng, count, lo, hi, alphabet):
    seen, words = set(), []
    while len(words) < count:
        w = _word(rng, lo, hi, alphabet)
        if w not in seen:
            seen.add(w)
            words.append(w)
    return words


def long_dictionary(rng):
    # The text is two dictionary words stuck together, so at least one sentence exists.
    words = _distinct_words(rng, 1000, 5, 10, 8)
    return {"s": words[0] + words[1], "word_dict": words}


def long_dictionary_no_cut(rng):
    # Every word is built from the first seven letters; the text uses the eighth, so no cut works.
    words = _distinct_words(rng, 1000, 5, 10, 7)
    return {"s": "h" * 20, "word_dict": words}
