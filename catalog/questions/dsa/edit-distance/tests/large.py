"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 500


def _word(rng, length):
    return "".join(chr(97 + rng.int(0, 25)) for _ in range(length))


def random_pair(rng):
    return {"word1": _word(rng, N), "word2": _word(rng, N)}


def all_swap(rng):
    return {"word1": "a" * N, "word2": "b" * N}


def shifted_copy(rng):
    word = _word(rng, N)
    return {"word1": word, "word2": word[1:] + "z"}
