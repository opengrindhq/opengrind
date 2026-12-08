"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

N = 100


def _word(rng, letters, length):
    return "".join(letters[rng.int(0, len(letters) - 1)] for _ in range(length))


def random_words(rng):
    # Short words over three letters, so many words repeat.
    words = [_word(rng, "abc", rng.int(1, 3)) for _ in range(N)]
    return {"words": words, "target": words[rng.int(0, N - 1)], "start_index": rng.int(0, N - 1)}


def long_words(rng):
    # Every word at the length limit, so the comparisons are long and no word repeats.
    words = [_word(rng, "abcdefghijklmnopqrstuvwxyz", 100) for _ in range(N)]
    return {"words": words, "target": words[rng.int(0, N - 1)], "start_index": rng.int(0, N - 1)}


def no_match(rng):
    # The target is made only of z, which no word uses, so the answer is -1.
    words = [_word(rng, "abcdefghijklmnopqrstuvwxy", rng.int(1, 100)) for _ in range(N)]
    return {"words": words, "target": "z" * 100, "start_index": rng.int(0, N - 1)}
