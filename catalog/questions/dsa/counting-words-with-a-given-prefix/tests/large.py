"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def _word(rng, alphabet, length):
    return "".join(alphabet[rng.int(0, len(alphabet) - 1)] for _ in range(length))


def full_length_prefix(rng):
    # The prefix is as long as a word can be, and one word is exactly the prefix while another is one letter short.
    p = "q" * 100
    return {"words": [p, "q" * 99, p + "", "r" + "q" * 99], "pref": p}


def all_same(rng):
    # Every word is the same and equals the prefix.
    return {"words": ["abc"] * 100, "pref": "abc"}


def random_binary(rng):
    # Short random words over two letters, so many share a prefix and some do not.
    words = [_word(rng, "ab", rng.int(1, 6)) for _ in range(100)]
    return {"words": words, "pref": _word(rng, "ab", rng.int(1, 2))}


def random_long(rng):
    # Long random words over three letters, with a prefix of up to three letters.
    words = [_word(rng, "xyz", rng.int(1, 100)) for _ in range(100)]
    return {"words": words, "pref": _word(rng, "xyz", rng.int(1, 3))}
