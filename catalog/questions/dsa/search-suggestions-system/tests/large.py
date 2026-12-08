"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def _word(rng, alphabet, low, high):
    return "".join(alphabet[rng.int(0, len(alphabet) - 1)] for _ in range(rng.int(low, high)))


def _distinct_words(rng, count, alphabet, low, high):
    seen = set()
    words = []
    while len(words) < count:
        word = _word(rng, alphabet, low, high)
        if word not in seen:
            seen.add(word)
            words.append(word)
    return words


def longest_names(rng):
    # Six names at the length limit that share a long run of a's and differ only in the last letter.
    names = ["a" * 2999 + chr(98 + i) for i in range(6)]
    return {"products": names, "search_word": "a" * 1000}


def binary_words(rng):
    return {"products": _distinct_words(rng, 1000, "ab", 1, 20), "search_word": _word(rng, "ab", 1000, 1000)}


def letters_small(rng):
    return {"products": _distinct_words(rng, 30, "abcde", 1, 6), "search_word": _word(rng, "abcde", 8, 8)}


def no_match_words(rng):
    # Names only use b and c, so no name can start with the a's typed in the search word.
    return {"products": _distinct_words(rng, 1000, "bc", 1, 20), "search_word": "a" * 1000}
