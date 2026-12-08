"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""


def _word(rng):
    length = rng.int(1, 10)
    return "".join(chr(97 + rng.int(0, 25)) for _ in range(length))


def _words(rng, count):
    return [_word(rng) for _ in range(count)]


def _first_letters(words):
    return "".join(word[0] for word in words)


def max_match(rng):
    # A full list of 100 words, with the target spelled from their first letters.
    words = _words(rng, 100)
    return {"words": words, "s": _first_letters(words)}


def max_one_off(rng):
    # The same kind of list, but the last letter of the target is changed.
    words = _words(rng, 100)
    s = _first_letters(words)
    other = "a" if s[-1] != "a" else "b"
    return {"words": words, "s": s[:-1] + other}


def max_all_a(rng):
    # Every word starts with a, and the target is 100 a's.
    words = ["a" + _word(rng)[1:] for _ in range(100)]
    return {"words": words, "s": "a" * 100}


def random_short(rng):
    # One letter short: 40 words, but the target spells only the first 39.
    words = _words(rng, 40)
    return {"words": words, "s": _first_letters(words[:39])}
