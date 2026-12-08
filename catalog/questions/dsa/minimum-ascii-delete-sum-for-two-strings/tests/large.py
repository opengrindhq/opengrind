"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Both strings stay at the 1000-letter limit and use lowercase letters only."""


def _word(rng, letters, length):
    return "".join(letters[rng.int(0, len(letters) - 1)] for _ in range(length))


def random_pair(rng):
    alphabet = "abcdefghijklmnopqrstuvwxyz"
    return {"s1": _word(rng, alphabet, 1000), "s2": _word(rng, alphabet, 1000)}


def reversed_pair(rng):
    word = _word(rng, "abcdefghijklmnopqrstuvwxyz", 1000)
    return {"s1": word, "s2": word[::-1]}


def two_alphabets(rng):
    return {"s1": _word(rng, "ab", 1000), "s2": _word(rng, "abc", 1000)}
