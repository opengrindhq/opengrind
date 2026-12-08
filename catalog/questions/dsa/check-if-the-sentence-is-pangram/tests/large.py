"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

ALPHABET = "abcdefghijklmnopqrstuvwxyz"


def random_letters(rng):
    # 1000 letters drawn from all 26: almost always a pangram, with plenty of repeats.
    return {"sentence": "".join(ALPHABET[rng.int(0, 25)] for _ in range(1000))}


def all_a(rng):
    return {"sentence": "a" * 1000}


def cycle_without_q(rng):
    # The alphabet without q, repeated out to the length limit: every letter but q is present.
    letters = ALPHABET.replace("q", "")
    return {"sentence": (letters * 40)[:1000]}
