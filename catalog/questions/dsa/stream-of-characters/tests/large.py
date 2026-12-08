"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the call sequence. Expected outputs are computed by the build, never written here."""

QUERIES = 40_000
WORDS = 2000


def _calls(words, letters):
    return {"calls": ["StreamChecker"] + ["query"] * len(letters), "inputs": [[words]] + [[c] for c in letters]}


def random_words(rng):
    # Small alphabet, so partial matches are common and every query does real work.
    words = ["".join("abc"[rng.int(0, 2)] for _ in range(rng.int(1, 200))) for _ in range(WORDS)]
    letters = ["abc"[rng.int(0, 2)] for _ in range(QUERIES)]
    return _calls(words, letters)


def deep_words(rng):
    # One word of 200 a's: each query walks back through the trie all the way to its end.
    words = ["a" * 200] + ["b" * rng.int(1, 200) for _ in range(WORDS - 1)]
    return _calls(words, ["a"] * QUERIES)


def no_match_words(rng):
    # Words use a to y, and the stream only sends z, so every query fails at once.
    words = ["".join("abcdefghijklmnopqrstuvwxy"[rng.int(0, 24)] for _ in range(rng.int(1, 200))) for _ in range(WORDS)]
    return _calls(words, ["z"] * QUERIES)
