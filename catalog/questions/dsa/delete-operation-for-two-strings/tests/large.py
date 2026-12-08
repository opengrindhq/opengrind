"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

N = 500


def _letters(rng, low, high, length):
    return "".join(chr(low + rng.int(0, high - low)) for _ in range(length))


def random_pair(rng):
    # Two words of random letters: most of each word is needed, and the answer is in the hundreds.
    return {"word1": _letters(rng, 97, 122, N), "word2": _letters(rng, 97, 122, N)}


def two_letter_pair(rng):
    # Only a and b, so many shared runs and a lot of work for any search that tries every choice.
    return {"word1": _letters(rng, 97, 98, N), "word2": _letters(rng, 97, 98, N - 7)}


def disjoint_pair(rng):
    # The two words share no letter at all, so every letter of both must go.
    return {"word1": _letters(rng, 97, 109, N), "word2": _letters(rng, 110, 122, N)}
