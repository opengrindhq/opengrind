"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_pair(rng):
    # A small k, so most answers are real factors rather than -1.
    n = rng.int(1, 1000)
    return {"n": n, "k": rng.int(1, min(n, 12))}


def near_top_pair(rng):
    # Numbers close to the limit of 1,000, with a small k.
    n = rng.int(961, 1000)
    return {"n": n, "k": rng.int(1, 12)}
