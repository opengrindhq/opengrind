"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000
LETTERS = "abcdefghijklmnopqrstuvwxyz"


def _word(rng, length):
    return "".join(LETTERS[rng.int(0, 25)] for _ in range(length))


def _relabel(rng, word):
    # Rename every letter to another letter, then shuffle the positions: the result is always close.
    names = list(LETTERS)
    rng.shuffle(names)
    renamed = [names[LETTERS.index(c)] for c in word]
    rng.shuffle(renamed)
    return "".join(renamed)


def shuffled_relabel(rng):
    word1 = _word(rng, N)
    return {"word1": word1, "word2": _relabel(rng, word1)}


def one_letter_changed(rng):
    word1 = _word(rng, N)
    word2 = list(_relabel(rng, word1))
    spot = rng.int(0, N - 1)
    word2[spot] = "a" if word2[spot] != "a" else "b"
    return {"word1": word1, "word2": "".join(word2)}


def all_a_but_one(rng):
    # The longest possible words, equal except for the last letter.
    return {"word1": "a" * N, "word2": "a" * (N - 1) + "b"}
