"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the call sequence.
Expected outputs are computed by the build, never written here."""

SMALL = "abcd"
ALPHA = "abcdefghijklmnopqrstuvwxyz"


def _word(rng, lo, hi, alphabet):
    return "".join(alphabet[rng.int(0, len(alphabet) - 1)] for _ in range(rng.int(lo, hi)))


def _calls(dictionary, queries):
    return {"calls": ["ValidWordAbbr"] + ["is_unique"] * len(queries),
            "inputs": [[dictionary]] + [[q] for q in queries]}


def big_dictionary(rng):
    words = [_word(rng, 3, 8, SMALL) for _ in range(30000)]
    queries = [_word(rng, 3, 8, SMALL) for _ in range(5000)]
    return _calls(words, queries)


def long_words(rng):
    words = [_word(rng, 15, 20, ALPHA) for _ in range(30000)]
    queries = [words[rng.int(0, 29999)] for _ in range(2500)] + [_word(rng, 15, 20, ALPHA) for _ in range(2500)]
    return _calls(words, queries)


def repeated_word(rng):
    w = _word(rng, 10, 20, ALPHA)
    queries = [w] + [_word(rng, 2, 5, "ab") for _ in range(4999)]
    return _calls([w] * 30000, queries)
