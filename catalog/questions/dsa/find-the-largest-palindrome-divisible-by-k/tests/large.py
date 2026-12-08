"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def max_length_k7(rng):
    return {"n": N, "k": 7}


def max_length_k9(rng):
    return {"n": N, "k": 9}


def random_length(rng):
    # Lengths just under the limit, so the answer is long but the case differs from the fixed ones.
    return {"n": rng.int(90_000, 99_998), "k": rng.int(1, 8)}
