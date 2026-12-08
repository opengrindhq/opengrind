"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

WORDS = 14
SUPPLY = 100


def random_pool(rng):
    words = ["".join(chr(97 + rng.int(0, 5)) for _ in range(rng.int(1, 15))) for _ in range(WORDS)]
    letters = [chr(97 + rng.int(0, 5)) for _ in range(SUPPLY)]
    score = [rng.int(0, 10) for _ in range(26)]
    return {"words": words, "letters": letters, "score": score}


def all_a_pool(rng):
    # Fourteen words of fifteen a's and a supply of a hundred a's: only six words fit.
    return {"words": ["a" * 15] * WORDS, "letters": ["a"] * SUPPLY, "score": [10] * 26}


def sparse_pool(rng):
    # Only three letters appear, so most words share the same scarce supply.
    words = ["".join(chr(97 + rng.int(0, 2)) for _ in range(rng.int(1, 15))) for _ in range(WORDS)]
    letters = [chr(97 + rng.int(0, 2)) for _ in range(SUPPLY)]
    score = [rng.int(0, 10) for _ in range(26)]
    return {"words": words, "letters": letters, "score": score}
