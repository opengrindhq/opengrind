"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
The expected answers are computed by the build, never written here."""

N = 30_000
LETTERS = "abcdefghijklmnopqrstuvwx"


def _word(rng):
    return "".join(LETTERS[rng.int(0, 23)] for _ in range(rng.int(1, 10)))


def random_words(rng):
    words = [_word(rng) for _ in range(N)]
    words[17] = "zz"
    words[N - 40] = "yy"
    return {"words": words, "word1": "zz", "word2": "yy"}


def far_apart(rng):
    # The two target words sit at the two ends of a long run of one filler word.
    words = ["x"] * N
    words[0] = "zz"
    words[N - 1] = "yy"
    return {"words": words, "word1": "zz", "word2": "yy"}


def clustered_pair(rng):
    # The two target words sit side by side in the middle of random filler.
    words = [_word(rng) for _ in range(N)]
    mid = rng.int(1_000, N - 1_000)
    words[mid] = "zz"
    words[mid + 1] = "yy"
    return {"words": words, "word1": "zz", "word2": "yy"}
