"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 300_000
VOWELS = "aeiouAEIOU"


def random_text(rng):
    return {"s": "".join(chr(rng.int(32, 126)) for _ in range(N))}


def vowels_only(rng):
    return {"s": "".join(VOWELS[rng.int(0, len(VOWELS) - 1)] for _ in range(N))}


def consonants_only(rng):
    return {"s": "b" * N}
