"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 300_000
LETTERS = "abcdefghijklmnopqrstuvwxyz"


def large_all_a(rng):
    # Every letter is a: the answer changes only the last letter.
    return {"s": "a" * N}


def large_random(rng):
    return {"s": "".join(LETTERS[rng.int(0, 25)] for _ in range(N))}


def large_few_letters(rng):
    # Only four letters, so a and the letters just before it come up in long mixed runs.
    pool = "abyz"
    return {"s": "".join(pool[rng.int(0, 3)] for _ in range(N))}
