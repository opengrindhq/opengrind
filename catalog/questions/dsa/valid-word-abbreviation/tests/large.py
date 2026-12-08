"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def _random_word(rng):
    return "".join(chr(97 + rng.int(0, 25)) for _ in range(20))


def random_skip(rng):
    # Skip the first fifteen letters, then keep the last five: a match.
    word = _random_word(rng)
    return {"word": word, "abbr": "15" + word[15:]}


def random_off_by_one(rng):
    # Same shape, but the count is one too small for the word.
    word = _random_word(rng)
    return {"word": word, "abbr": "15" + word[14:]}
