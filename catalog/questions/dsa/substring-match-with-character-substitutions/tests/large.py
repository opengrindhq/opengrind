"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

ALPHABET = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789"
N = 5000
M = 2500


def random_text(rng):
    s = "".join(ALPHABET[rng.int(0, 61)] for _ in range(N))
    sub = "".join(ALPHABET[rng.int(0, 61)] for _ in range(M))
    pairs = [(x, y) for x in ALPHABET for y in ALPHABET if x != y]
    return {"s": s, "sub": sub, "mappings": [[x, y] for x, y in rng.sample(pairs, 1000)]}


def dense_miss(rng):
    # Almost every window matches for a long way before the final letter fails.
    return {"s": "a" * N, "sub": "a" * (M - 1) + "b", "mappings": []}


def mapped_everything(rng):
    letters = "abc"
    s = "".join(letters[rng.int(0, 2)] for _ in range(N))
    sub = "".join(letters[rng.int(0, 2)] for _ in range(1000))
    return {"s": s, "sub": sub, "mappings": [[x, y] for x in letters for y in letters if x != y]}
