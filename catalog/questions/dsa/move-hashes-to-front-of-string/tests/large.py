# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.

N = 100_000
ALPHABET = "abcdefghijklmnopqrstuvwxyz0123456789 #"


def random_text(rng):
    return {"text": "".join(ALPHABET[rng.int(0, len(ALPHABET) - 1)] for _ in range(N))}


def hash_heavy(rng):
    # About two thirds of the characters are hashes.
    return {"text": "".join("#" if rng.int(0, 2) else "x" for _ in range(N))}


def hash_last(rng):
    # Letters repeat from a to z, with one hash at the very end.
    return {"text": "".join(chr(ord('a') + i % 26) for i in range(N - 1)) + "#"}
