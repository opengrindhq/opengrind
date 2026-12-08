"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the call sequence.
Expected outputs are computed by the build, never written here."""

WORDS = 10_000
CALLS = 10_000


def _session(words, queries):
    return {"calls": ["WordFilter"] + ["f"] * len(queries), "inputs": [[words]] + [[p, s] for p, s in queries]}


def _word(rng, alphabet, lo, hi):
    return "".join(alphabet[rng.int(0, len(alphabet) - 1)] for _ in range(rng.int(lo, hi)))


def random_words(rng):
    # Short words over four letters. Each call takes a real prefix and suffix of some word, so most calls hit.
    words = [_word(rng, "abcd", 1, 7) for _ in range(WORDS)]
    queries = []
    for _ in range(CALLS):
        w = words[rng.int(0, WORDS - 1)]
        a = rng.int(1, len(w))
        b = rng.int(1, len(w))
        queries.append([w[:a], w[len(w) - b:]])
    return _session(words, queries)


def same_words(rng):
    # Every word is the same, so every call that matches has the same answer: the last index.
    words = ["aaaaaaa"] * WORDS
    queries = [["a" * rng.int(1, 7), "a" * rng.int(1, 7)] for _ in range(CALLS)]
    return _session(words, queries)


def mostly_misses(rng):
    # Words use the first half of the alphabet; every call starts with a letter from the second half.
    words = [_word(rng, "abcdefghijklm", 7, 7) for _ in range(WORDS)]
    queries = [[_word(rng, "nopqrstuvwxyz", 1, 7), _word(rng, "abcdefghijklmnopqrstuvwxyz", 1, 7)] for _ in range(CALLS)]
    return _session(words, queries)
