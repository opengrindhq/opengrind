"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

ALPHABET = "abcdefghijklmnopqrstuvwxyz"


def random_sparse(rng):
    letters = rng.sample(list(ALPHABET), 16)
    pairs = [x + y for x in letters for y in letters]
    return {"words": rng.sample(pairs, 40)}


def random_dense(rng):
    letters = rng.sample(list(ALPHABET), 16)
    pairs = [x + y for x in letters for y in letters]
    return {"words": rng.sample(pairs, 200)}


def complete_sixteen(rng):
    # Every two different letters in one order: a loop through all sixteen.
    letters = rng.sample(list(ALPHABET), 16)
    return {"words": [x + y for x in letters for y in letters if x != y]}


def all_pairs_sixteen(rng):
    # Every possible word over sixteen letters, doubled letters included.
    letters = rng.sample(list(ALPHABET), 16)
    return {"words": [x + y for x in letters for y in letters]}


def dag_sixteen(rng):
    # Words only point forward through a random order of sixteen letters, so no loop forms.
    letters = rng.sample(list(ALPHABET), 16)
    pairs = [letters[i] + letters[j] for i in range(16) for j in range(i + 1, 16)]
    return {"words": rng.sample(pairs, 100)}
