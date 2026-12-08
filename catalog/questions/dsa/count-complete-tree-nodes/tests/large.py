"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

N = 50_000


def random_tree(rng):
    return {"root": [rng.int(0, 50_000) for _ in range(N)]}


def perfect_tree(rng):
    # 2^15 - 1 nodes: every level is full, and every value is at the limit.
    return {"root": [50_000] * 32_767}


def lopsided_tree(rng):
    # One node short of the limit, so the last level is only partly full.
    return {"root": [rng.int(0, 50_000) for _ in range(N - 1)]}
