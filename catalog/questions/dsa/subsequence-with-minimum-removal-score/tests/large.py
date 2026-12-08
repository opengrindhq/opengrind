"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def _letters(rng, alphabet, length):
    return "".join(alphabet[rng.int(0, len(alphabet) - 1)] for _ in range(length))


def random_pair(rng):
    # Both strings random over three letters, so the kept prefix and suffix meet somewhere in the middle.
    return {"s": _letters(rng, "abc", N), "t": _letters(rng, "abc", N)}


def binary_pair(rng):
    # Two letters, and t a little shorter than s.
    return {"s": _letters(rng, "ab", N), "t": _letters(rng, "ab", N - 1000)}


def no_shared_letters(rng):
    # s is all z and t is all a: nothing can be kept, so every character of t must go.
    return {"s": "z" * N, "t": "a" * N}
