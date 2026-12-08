"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 3000


def binary_random(rng):
    # Two random strings over just a and b: many ties, so the tie-breaking runs long.
    return {
        "word1": "".join(chr(97 + rng.int(0, 1)) for _ in range(N)),
        "word2": "".join(chr(97 + rng.int(0, 1)) for _ in range(N)),
    }


def alphabet_random(rng):
    # Two random strings over all 26 letters: ties are rare, so the first letters usually decide.
    return {
        "word1": "".join(chr(97 + rng.int(0, 25)) for _ in range(N)),
        "word2": "".join(chr(97 + rng.int(0, 25)) for _ in range(N)),
    }


def all_a(rng):
    # Every letter the same except the last of word2: each comparison runs to the end of the strings.
    return {"word1": "a" * N, "word2": "a" * (N - 1) + "b"}
