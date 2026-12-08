"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 30
SMALL_ALPHABET = "abc"
WIDE_ALPHABET = "abcdefgh"


def _random_text(rng, alphabet, length):
    return "".join(alphabet[rng.int(0, len(alphabet) - 1)] for _ in range(length))


def _scramble(rng, text):
    # Scramble a string the way the statement describes, choosing every cut and swap at random.
    if len(text) == 1:
        return text
    cut = rng.int(1, len(text) - 1)
    first = _scramble(rng, text[:cut])
    second = _scramble(rng, text[cut:])
    if rng.int(0, 1) == 1:
        return second + first
    return first + second


def long_true(rng):
    # A long string and a real scramble of it: the answer is yes.
    s1 = _random_text(rng, SMALL_ALPHABET, N)
    return {"s1": s1, "s2": _scramble(rng, s1)}


def long_anagram(rng):
    # The same letters in a random order: usually not a scramble, and the letter check cannot tell.
    s1 = _random_text(rng, WIDE_ALPHABET, N)
    letters = list(s1)
    rng.shuffle(letters)
    return {"s1": s1, "s2": "".join(letters)}


def long_unrelated(rng):
    # Two unrelated strings of the maximum length.
    return {"s1": _random_text(rng, WIDE_ALPHABET, N), "s2": _random_text(rng, WIDE_ALPHABET, N)}
