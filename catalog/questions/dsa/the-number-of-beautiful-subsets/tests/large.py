"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 18


def random_sparse(rng):
    # Values and gap spread over the range: few clashes.
    return {"nums": [rng.int(1, 1000) for _ in range(N)], "k": rng.int(1, 1000)}


def random_dense(rng):
    # Small values and a small gap: many clashes, and repeated values.
    return {"nums": [rng.int(1, 30) for _ in range(N)], "k": rng.int(1, 10)}
