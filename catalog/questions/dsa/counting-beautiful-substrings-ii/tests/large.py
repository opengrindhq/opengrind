"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 50_000


def random_letters(rng):
    return {"s": "".join(chr(97 + rng.int(0, 25)) for _ in range(N)), "k": rng.int(1, 1000)}


def tiny_alphabet(rng):
    # Two vowels and one consonant only, so the running balance wanders and many substrings come close to equal.
    return {"s": "".join("aeb"[rng.int(0, 2)] for _ in range(N)), "k": rng.int(1, 1000)}


def all_vowels(rng):
    # No consonant at all, so no substring can be beautiful.
    return {"s": "ae" * 25_000, "k": 1000}
