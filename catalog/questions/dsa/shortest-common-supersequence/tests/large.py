"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

LOWER = "abcdefghijklmnopqrstuvwxyz"


def _letters(rng, n, alphabet):
    return "".join(alphabet[rng.int(0, len(alphabet) - 1)] for _ in range(n))


def random_letters(rng):
    return {"str1": _letters(rng, 1000, LOWER), "str2": _letters(rng, 1000, LOWER)}


def two_letters(rng):
    return {"str1": _letters(rng, 1000, "ab"), "str2": _letters(rng, 1000, "ab")}


def contained(rng):
    # The second word is picked out of the first, so the answer is the first word itself.
    base = _letters(rng, 1000, LOWER)
    picks = sorted(rng.sample(range(1000), 500))
    return {"str1": base, "str2": "".join(base[i] for i in picks)}


def same_letter(rng):
    return {"str1": "q" * 1000, "str2": "q" * 1000}
